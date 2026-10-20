using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Application.Mapper;
using FlotaVehicular.Domain.DTO.PatternResult;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Exceptions;
using FlotaVehicular.Domain.Queries;
using FlotaVehicular.Infrastructure.Interfaces;
using MapsterMapper;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
namespace FlotaVehicular.Application.Implementation;

public class VehiculoService : IVehiculoService
{
    public const int MaxImageBytes = 5 * 1024 * 1024;

    private readonly IVehiculoRepository _repository;
    private readonly IVehiculoImageStorage _images;
    private readonly IMapper _mapper;
    private readonly ILogger<VehiculoService> _logger;

    public VehiculoService(
        IVehiculoRepository repository,
        IVehiculoImageStorage images,
        IMapper mapper,
        ILogger<VehiculoService> logger)
    {
        _repository = repository;
        _images = images;
        _mapper = mapper;
        _logger = logger;
    }


    public async Task<Result<IEnumerable<VehiculoListDto>>> GetAllAsync(
        VehiculoFiltroDto filtro)
    {
        var vehiculos = await _repository.GetAllAsync(
            filtro.IdCategoria, filtro.Estado);

        var data = _mapper.Map<IEnumerable<VehiculoListDto>>(
            vehiculos);

        return Result<IEnumerable<VehiculoListDto>>.Success(data);
    }


    public async Task<Result<VehiculoDetailDto>> GetByIdAsync(int id)
    {
        var vehiculo = await _repository.GetByIdAsync(id);

        if (vehiculo is null)
            return Result<VehiculoDetailDto>.Failure(
                404, "Not Found", $"El vehículo {id} no existe.");

        var data = _mapper.Map<VehiculoDetailDto>(vehiculo);

        return Result<VehiculoDetailDto>.Success(data);
    }


    public async Task<Result<VehiculoDetailDto>> AddAsync(
        VehiculoCreateDto dto)
    {
        if (!await _repository.CategoriaExisteAsync(dto.IdCategoria))
            return Result<VehiculoDetailDto>.Failure(
                400, "Bad Request",
                "La categoría indicada no existe.");

        string codigo = dto.Codigo.Trim().ToUpperInvariant();
        string placa = dto.Placa.Trim().ToUpperInvariant();

        if (await _repository.CodigoExisteAsync(codigo))
            return Result<VehiculoDetailDto>.Failure(
                409, "Conflict",
                "Ya existe un vehículo con ese código.");

        if (await _repository.PlacaExisteAsync(placa))
            return Result<VehiculoDetailDto>.Failure(
                409, "Conflict",
                "Ya existe un vehículo con esa placa.");

        var vehiculo = _mapper.Map<Vehiculo>(dto);

        vehiculo.Codigo = codigo;
        vehiculo.Placa = placa;
        vehiculo.Estado = "Operativo";
        vehiculo.Activo = true;

        await _repository.AddAsync(vehiculo);

        var creado = await _repository.GetByIdAsync(
            vehiculo.IdVehiculo);

        if (creado is null)
            return Result<VehiculoDetailDto>.Failure(
                500, "Internal Server Error",
                "No se pudo consultar el vehículo creado.");

        var data = _mapper.Map<VehiculoDetailDto>(creado);

        return Result<VehiculoDetailDto>.Success(
            data, 201, "Created",
            "Vehículo registrado correctamente.");
    }

    public async Task<Result<VehiculoDetailDto>> UpdateAsync(
        int id, VehiculoUpdateDto dto)
    {
        var actual = await _repository.GetByIdAsync(id);

        if (actual is null)
            return Result<VehiculoDetailDto>.Failure(
                404, "Not Found", $"El vehículo {id} no existe.");

        if (!actual.Activo || actual.Estado == "Dado de Baja")
            return Result<VehiculoDetailDto>.Failure(
                409, "Conflict",
                "No se puede modificar un vehículo dado de baja.");

        if (dto.KilometrajeActual < actual.KilometrajeActual)
            return Result<VehiculoDetailDto>.Failure(
                400, "Bad Request",
                "El kilometraje actual no puede disminuir.");

        if (!await _repository.CategoriaExisteAsync(dto.IdCategoria))
            return Result<VehiculoDetailDto>.Failure(
                400, "Bad Request",
                "La categoría indicada no existe.");

        string codigo = dto.Codigo.Trim().ToUpperInvariant();
        string placa = dto.Placa.Trim().ToUpperInvariant();

        if (await _repository.CodigoExisteAsync(codigo, id))
            return Result<VehiculoDetailDto>.Failure(
                409, "Conflict",
                "Ya existe un vehículo con ese código.");

        if (await _repository.PlacaExisteAsync(placa, id))
            return Result<VehiculoDetailDto>.Failure(
                409, "Conflict",
                "Ya existe un vehículo con esa placa.");

        // Actualiza los datos permitidos sobre la entidad existente
        _mapper.Map<VehiculoUpdateDto, Vehiculo>(dto, actual);

        actual.Codigo = codigo;
        actual.Placa = placa;

        await _repository.UpdateAsync(actual);

        return await GetByIdAsync(id);
    }

    public async Task<Result<int>> DeleteAsync(int id)
    {
        var vehiculo = await _repository.GetByIdAsync(id);

        if (vehiculo is null)
            return Result<int>.Failure(
                404, "Not Found", $"El vehículo {id} no existe.");

        if (!vehiculo.Activo)
            return Result<int>.Failure(
                409, "Conflict",
                "El vehículo ya está dado de baja.");

        bool eliminado = await _repository.TryDeactivateAsync(
            id, vehiculo.RowVersion);

        if (!eliminado)
            return Result<int>.Failure(
                409, "Conflict",
                "El vehículo tiene órdenes abiertas o fue modificado.");

        return Result<int>.Success(
            id, 200, "OK",
            "Vehículo dado de baja correctamente.");
    }

    public async Task<Result<VehiculoDetailDto>> ChangeStateAsync(
        int id, VehiculoEstadoDto dto)
    {
        var vehiculo = await _repository.GetByIdAsync(id);

        if (vehiculo is null)
            return Result<VehiculoDetailDto>.Failure(
                404, "Not Found", $"El vehículo {id} no existe.");

        if (!vehiculo.Activo)
            return Result<VehiculoDetailDto>.Failure(
                409, "Conflict",
                "El vehículo está dado de baja.");

        if (dto.Estado != "Fuera de Servicio" &&
            dto.Estado != "Dado de Baja")
            return Result<VehiculoDetailDto>.Failure(
                400, "Bad Request",
                "El estado administrativo no es válido.");

        bool actualizado = await _repository.TryChangeStateAsync(
            id, vehiculo.RowVersion, dto.Estado);

        if (!actualizado)
            return Result<VehiculoDetailDto>.Failure(
                409, "Conflict",
                "El vehículo tiene órdenes abiertas o fue modificado.");

        return await GetByIdAsync(id);
    }

    // IMAGEN DEL VEHICULO
    public async Task<Result<VehiculoDetailDto>> UploadImageAsync(
        int id, Stream content, string fileName)
    {
        var vehiculo = await _repository.GetByIdAsync(id);

        if (vehiculo is null)
            return Result<VehiculoDetailDto>.Failure(
                404, "Not Found", $"El vehículo {id} no existe.");

        if (!vehiculo.Activo)
            return Result<VehiculoDetailDto>.Failure(
                409, "Conflict",
                "No se puede modificar un vehículo dado de baja.");

        string extension =
            Path.GetExtension(fileName).ToLowerInvariant();

        if (extension is not (".png" or ".jpg" or ".jpeg"))
            return Result<VehiculoDetailDto>.Failure(
                400, "Bad Request",
                "Solo se permiten imágenes PNG o JPEG.");

        using var buffer = new MemoryStream();
        byte[] chunk = new byte[81920];
        int read;

        while ((read = await content.ReadAsync(chunk)) > 0)
        {
            if (buffer.Length + read > MaxImageBytes)
                return Result<VehiculoDetailDto>.Failure(
                    400, "Bad Request",
                    "La imagen no puede superar 5 MB.");

            await buffer.WriteAsync(chunk.AsMemory(0, read));
        }

        byte[] bytes = buffer.ToArray();

        bool png = bytes.Length >= 45 &&
            bytes.AsSpan(0, 8).SequenceEqual(
                new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) &&
            bytes.AsSpan(12, 4).SequenceEqual("IHDR"u8) &&
            bytes.AsSpan(bytes.Length - 12).SequenceEqual(
                new byte[] { 0, 0, 0, 0, 73, 69, 78, 68, 174, 66, 96, 130 });

        bool jpeg = bytes.Length >= 20 &&
            bytes[0] == 255 &&
            bytes[1] == 216 &&
            bytes[2] == 255 &&
            bytes[^2] == 255 &&
            bytes[^1] == 217;

        if ((extension == ".png" && !png) ||
            (extension != ".png" && !jpeg))
            return Result<VehiculoDetailDto>.Failure(
                400, "Bad Request",
                "El contenido no corresponde a una imagen válida.");

        buffer.Position = 0;

        string nuevaImagen =
            await _images.SaveAsync(buffer, extension);

        string? anterior = vehiculo.Imagen;

        try
        {
            vehiculo.Imagen = nuevaImagen;
            await _repository.UpdateAsync(vehiculo);
        }
        catch
        {
            await BorrarImagenAsync(nuevaImagen, id);
            throw;
        }

        if (!string.IsNullOrEmpty(anterior))
            await BorrarImagenAsync(anterior, id);

        return await GetByIdAsync(id);
    }

    private async Task BorrarImagenAsync(string nombre, int id)
    {
        try
        {
            await _images.DeleteAsync(nombre);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "No se pudo eliminar la imagen del vehículo {VehiculoId}.",
                id);
        }
    }
}
