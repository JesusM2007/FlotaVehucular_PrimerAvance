using System.ComponentModel.DataAnnotations;
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Application.Mapper;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Exceptions;
using FlotaVehicular.Domain.Queries;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
namespace FlotaVehicular.Application.Implementation;

public class VehiculoService(IVehiculoRepository repository, IVehiculoImageStorage images,
    ILogger<VehiculoService> logger) : IVehiculoService
{
    public const int MaxImageBytes = 5 * 1024 * 1024;

    public async Task<List<VehiculoListDto>> GetAllAsync(VehiculoFiltroDto filtro)
    {
        Validate(filtro);
        return (await repository.GetAllAsync(filtro.IdCategoria, filtro.Estado)).Select(VehiculoMapper.ToList).ToList();
    }
    public async Task<VehiculoDetailDto> GetByIdAsync(int id) => VehiculoMapper.ToDetail(await Find(id));

    public async Task<VehiculoDetailDto> AddAsync(VehiculoCreateDto dto)
    {
        Validate(dto);
        await ValidateReferences(dto);
        var vehicle = new Vehiculo { Estado = "Operativo", Activo = true };
        VehiculoMapper.Apply(dto, vehicle);
        await repository.AddAsync(vehicle);
        return await GetByIdAsync(vehicle.IdVehiculo);
    }

    public async Task<VehiculoDetailDto> UpdateAsync(int id, VehiculoUpdateDto dto)
    {
        var current = (await Find(id)).Vehiculo;
        EnsureActive(current);
        Validate(dto);
        if (dto.KilometrajeActual < current.KilometrajeActual)
            throw new BusinessValidationException("El kilometraje actual no puede disminuir.");
        await ValidateReferences(dto, id);
        VehiculoMapper.Apply(dto, current);
        await repository.UpdateAsync(current);
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var current = await Find(id);
        if (current.CantidadOrdenes != 0)
            throw new ConflictException("No se puede dar de baja un vehículo con órdenes asociadas.");
        if (!await repository.TryDeactivateAsync(id, current.Vehiculo.RowVersion))
            throw new ConflictException("El vehículo cambió o tiene órdenes asociadas. Consulte sus datos nuevamente.");
    }

    public async Task<VehiculoDetailDto> ChangeStateAsync(int id, VehiculoEstadoDto dto)
    {
        var current = (await Find(id)).Vehiculo;
        Validate(dto);
        EnsureActive(current);
        if (!await repository.TryChangeStateAsync(id, current.RowVersion, dto.Estado))
            throw new ConflictException("El vehículo tiene órdenes abiertas o fue modificado por otra solicitud.");
        return await GetByIdAsync(id);
    }

    public async Task<VehiculoDetailDto> UploadImageAsync(int id, Stream content, string fileName)
    {
        var current = (await Find(id)).Vehiculo;
        EnsureActive(current);
        string extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (extension is not (".png" or ".jpg" or ".jpeg"))
            throw new BusinessValidationException("Solo se permiten imágenes PNG o JPEG.");
        using var buffer = new MemoryStream();
        byte[] chunk = new byte[81920];
        int read;
        while ((read = await content.ReadAsync(chunk)) > 0)
        {
            if (buffer.Length + read > MaxImageBytes)
                throw new BusinessValidationException("La imagen no puede superar 5 MB.");
            await buffer.WriteAsync(chunk.AsMemory(0, read));
        }
        byte[] bytes = buffer.ToArray();
        bool png = bytes.Length >= 45 && bytes.AsSpan(0, 8).SequenceEqual(new byte[] {137,80,78,71,13,10,26,10}) &&
            bytes.AsSpan(12, 4).SequenceEqual("IHDR"u8) &&
            bytes.AsSpan(bytes.Length - 12).SequenceEqual(new byte[] {0,0,0,0,73,69,78,68,174,66,96,130});
        bool jpeg = bytes.Length >= 20 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255 && bytes[^2] == 255 && bytes[^1] == 217;
        if ((extension == ".png" && !png) || (extension != ".png" && !jpeg))
            throw new BusinessValidationException("El contenido del archivo no corresponde a una imagen PNG o JPEG válida.");
        buffer.Position = 0;
        string saved = await images.SaveAsync(buffer, extension);
        string? previous = current.Imagen;
        try
        {
            current.Imagen = saved;
            await repository.UpdateAsync(current);
        }
        catch
        {
            await Cleanup(saved, id);
            throw;
        }
        if (!string.IsNullOrEmpty(previous)) await Cleanup(previous, id);
        return await GetByIdAsync(id);
    }

    private async Task Cleanup(string name, int id)
    {
        try { await images.DeleteAsync(name); }
        catch (Exception ex) { logger.LogWarning(ex, "No se pudo limpiar imagen del vehículo {VehiculoId}.", id); }
    }
    private async Task<VehiculoConsulta> Find(int id) =>
        await repository.GetByIdAsync(id) ?? throw new NotFoundException($"El vehículo {id} no existe.");
    private async Task ValidateReferences(VehiculoCreateDto dto, int? id = null)
    {
        if (!await repository.CategoriaExisteAsync(dto.IdCategoria))
            throw new BusinessValidationException("La categoría indicada no existe.");
        if (await repository.CodigoExisteAsync(dto.Codigo.Trim().ToUpperInvariant(), id))
            throw new ConflictException("Ya existe un vehículo con ese código.");
        if (await repository.PlacaExisteAsync(dto.Placa.Trim().ToUpperInvariant(), id))
            throw new ConflictException("Ya existe un vehículo con esa placa.");
    }
    private static void EnsureActive(Vehiculo v)
    {
        if (!v.Activo || v.Estado == "Dado de Baja")
            throw new ConflictException("No se puede modificar un vehículo dado de baja.");
    }
    private static void Validate(object dto)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(dto, new ValidationContext(dto), errors, true))
            throw new BusinessValidationException(string.Join(" ", errors.Select(e => e.ErrorMessage)));
    }
}
