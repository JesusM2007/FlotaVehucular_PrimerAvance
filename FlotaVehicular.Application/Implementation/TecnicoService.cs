using System.ComponentModel.DataAnnotations;
using FlotaVehicular.Application.DTO;
using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Application.Mapper;
using FlotaVehicular.Domain.Exceptions;
using FlotaVehicular.Domain.Queries;
using FlotaVehicular.Infrastructure.Interfaces;

namespace FlotaVehicular.Application.Implementation;

public class TecnicoService(ITecnicoRepository repository) : ITecnicoService
{
    public async Task<List<TecnicoListDto>> GetAllAsync(TecnicoFiltroDto filtro)
    {
        Validar(filtro);
        return (await repository.GetAllAsync(filtro.Disponibilidad, filtro.IdEspecialidad))
            .Select(TecnicoMapper.ToListDto).ToList();
    }

    public async Task<TecnicoDetailDto> GetByIdAsync(int id) =>
        TecnicoMapper.ToDetailDto(await ObtenerAsync(id));

    public async Task<TecnicoDetailDto> AddAsync(TecnicoCreateDto dto)
    {
        Validar(dto);
        var tecnico = TecnicoMapper.ToEntity(dto);
        if (await repository.ExisteIdentificacionAsync(tecnico.Identificacion))
            throw new ConflictException("Ya existe un técnico con esa identificación.");

        var creado = await repository.AddAsync(tecnico);
        return TecnicoMapper.ToDetailDto(new TecnicoConsulta { Tecnico = creado });
    }

    public async Task<TecnicoDetailDto> UpdateAsync(int id, TecnicoUpdateDto dto)
    {
        var consulta = await ObtenerAsync(id);
        Validar(dto);
        var datos = TecnicoMapper.ToEntity(dto);
        if (await repository.ExisteIdentificacionAsync(datos.Identificacion, id))
            throw new ConflictException("Ya existe un técnico con esa identificación.");

        var existente = consulta.Tecnico;
        existente.NombreCompleto = datos.NombreCompleto;
        existente.Identificacion = datos.Identificacion;
        existente.Contacto = datos.Contacto;
        existente.Disponibilidad = datos.Disponibilidad;
        existente.TarifaPorHora = datos.TarifaPorHora;
        await repository.UpdateAsync(existente);
        return TecnicoMapper.ToDetailDto(consulta);
    }

    public async Task DeleteAsync(int id)
    {
        await ObtenerAsync(id);
        if (await repository.TieneEspecialidadesAsync(id))
            throw new ConflictException("No se puede eliminar un técnico con especialidades asociadas; desasócielas primero.");
        if (await repository.TieneAsignacionesAsync(id))
            throw new ConflictException("No se puede eliminar un técnico con órdenes asignadas.");
        if (!await repository.DeleteAsync(id))
            throw new NotFoundException($"El técnico {id} no existe.");
    }

    public async Task<TecnicoDetailDto> AsociarEspecialidadAsync(int id, AsignarEspecialidadDto dto)
    {
        await ObtenerAsync(id);
        Validar(dto);
        if (!await repository.EspecialidadExisteAsync(dto.IdEspecialidad))
            throw new NotFoundException($"La especialidad {dto.IdEspecialidad} no existe.");
        if (await repository.TieneEspecialidadAsync(id, dto.IdEspecialidad))
            throw new ConflictException("El técnico ya tiene esa especialidad asociada.");

        await repository.AsociarEspecialidadAsync(id, dto.IdEspecialidad, dto.NivelCertificacion.Trim(), dto.FechaDesde.Date);
        return await GetByIdAsync(id);
    }

    public async Task<TecnicoDetailDto> DesasociarEspecialidadAsync(int id, int idEspecialidad)
    {
        await ObtenerAsync(id);
        if (!await repository.DesasociarEspecialidadAsync(id, idEspecialidad))
            throw new NotFoundException("El técnico no tiene esa especialidad asociada.");
        return await GetByIdAsync(id);
    }

    private async Task<TecnicoConsulta> ObtenerAsync(int id) =>
        await repository.GetByIdAsync(id) ?? throw new NotFoundException($"El técnico {id} no existe.");

    private static void Validar(object dto)
    {
        // Reutiliza las reglas del contrato si el servicio se invoca fuera de MVC.
        var errores = new List<ValidationResult>();
        if (!Validator.TryValidateObject(dto, new ValidationContext(dto), errores, true))
            throw new BusinessValidationException(string.Join(" ", errores.Select(e => e.ErrorMessage)));
    }
}
