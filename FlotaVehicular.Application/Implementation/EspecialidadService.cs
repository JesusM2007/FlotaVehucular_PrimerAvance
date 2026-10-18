using System.ComponentModel.DataAnnotations;
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Application.Mapper;
using FlotaVehicular.Domain.Exceptions;
using FlotaVehicular.Domain.Queries;
using FlotaVehicular.Infrastructure.Interfaces;

namespace FlotaVehicular.Application.Implementation;

public class EspecialidadService(IEspecialidadRepository repository) : IEspecialidadService
{
    public async Task<List<EspecialidadListDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(EspecialidadMapper.ToListDto).ToList();

    public async Task<EspecialidadDetailDto> GetByIdAsync(int id) =>
        EspecialidadMapper.ToDetailDto(await ObtenerAsync(id));

    public async Task<EspecialidadDetailDto> AddAsync(EspecialidadCreateDto dto)
    {
        Validar(dto);
        var especialidad = EspecialidadMapper.ToEntity(dto);
        if (await repository.ExisteNombreAsync(especialidad.Nombre))
            throw new ConflictException("Ya existe una especialidad con ese nombre.");

        var creada = await repository.AddAsync(especialidad);
        return EspecialidadMapper.ToDetailDto(new EspecialidadConsulta { Especialidad = creada });
    }

    public async Task<EspecialidadDetailDto> UpdateAsync(int id, EspecialidadUpdateDto dto)
    {
        var consulta = await ObtenerAsync(id);
        Validar(dto);
        var datos = EspecialidadMapper.ToEntity(dto);
        if (await repository.ExisteNombreAsync(datos.Nombre, id))
            throw new ConflictException("Ya existe una especialidad con ese nombre.");

        var existente = consulta.Especialidad;
        existente.Nombre = datos.Nombre;
        existente.Descripcion = datos.Descripcion;
        await repository.UpdateAsync(existente);
        return EspecialidadMapper.ToDetailDto(consulta);
    }

    public async Task DeleteAsync(int id)
    {
        await ObtenerAsync(id);
        if (await repository.TieneTecnicosAsync(id))
            throw new ConflictException("No se puede eliminar una especialidad con técnicos asociados.");
        if (!await repository.DeleteAsync(id))
            throw new NotFoundException($"La especialidad {id} no existe.");
    }

    private async Task<EspecialidadConsulta> ObtenerAsync(int id) =>
        await repository.GetByIdAsync(id) ?? throw new NotFoundException($"La especialidad {id} no existe.");

    private static void Validar(object dto)
    {
        // Reutiliza las reglas del contrato si el servicio se invoca fuera de MVC.
        var errores = new List<ValidationResult>();
        if (!Validator.TryValidateObject(dto, new ValidationContext(dto), errores, true))
            throw new BusinessValidationException(string.Join(" ", errores.Select(e => e.ErrorMessage)));
    }
}
