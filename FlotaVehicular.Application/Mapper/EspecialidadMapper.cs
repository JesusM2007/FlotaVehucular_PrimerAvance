using FlotaVehicular.Application.DTO;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;

namespace FlotaVehicular.Application.Mapper;

public static class EspecialidadMapper
{
    public static Especialidad ToEntity(EspecialidadCreateDto dto) => new()
    {
        Nombre = dto.Nombre.Trim(),
        Descripcion = dto.Descripcion?.Trim()
    };

    public static EspecialidadListDto ToListDto(EspecialidadConsulta consulta) => new()
    {
        IdEspecialidad = consulta.Especialidad.IdEspecialidad,
        Nombre = consulta.Especialidad.Nombre,
        CantidadTecnicos = consulta.CantidadTecnicos
    };

    public static EspecialidadDetailDto ToDetailDto(EspecialidadConsulta consulta) => new()
    {
        IdEspecialidad = consulta.Especialidad.IdEspecialidad,
        Nombre = consulta.Especialidad.Nombre,
        Descripcion = consulta.Especialidad.Descripcion,
        CantidadTecnicos = consulta.CantidadTecnicos,
        Tecnicos = consulta.Especialidad.TecnicoEspecialidades
            .OrderBy(te => te.Tecnico.NombreCompleto)
            .Select(te => new EspecialidadTecnicoDto
            {
                IdTecnico = te.IdTecnico,
                NombreCompleto = te.Tecnico.NombreCompleto,
                NivelCertificacion = te.NivelCertificacion,
                Disponibilidad = te.Tecnico.Disponibilidad
            }).ToList()
    };
}
