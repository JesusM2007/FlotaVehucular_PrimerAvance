using FlotaVehicular.Application.DTO;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;

namespace FlotaVehicular.Application.Mapper;

public static class TecnicoMapper
{
    public static Tecnico ToEntity(TecnicoCreateDto dto) => new()
    {
        NombreCompleto = dto.NombreCompleto.Trim(),
        Identificacion = dto.Identificacion.Trim().ToUpperInvariant(),
        Contacto = dto.Contacto?.Trim(),
        Disponibilidad = dto.Disponibilidad,
        TarifaPorHora = dto.TarifaPorHora
    };

    public static TecnicoListDto ToListDto(TecnicoConsulta consulta)
    {
        var dto = new TecnicoListDto { CantidadEspecialidades = consulta.CantidadEspecialidades };
        FillCommon(dto, consulta.Tecnico);
        return dto;
    }

    public static TecnicoDetailDto ToDetailDto(TecnicoConsulta consulta)
    {
        var tecnico = consulta.Tecnico;
        var dto = new TecnicoDetailDto
        {
            Contacto = tecnico.Contacto,
            CantidadEspecialidades = consulta.CantidadEspecialidades,
            Especialidades = tecnico.TecnicoEspecialidades
                .OrderBy(te => te.Especialidad.Nombre)
                .Select(te => new TecnicoEspecialidadDto
                {
                    IdEspecialidad = te.IdEspecialidad,
                    Nombre = te.Especialidad.Nombre,
                    NivelCertificacion = te.NivelCertificacion,
                    FechaDesde = te.FechaDesde,
                    AntiguedadAnios = Antiguedad(te.FechaDesde)
                }).ToList()
        };
        FillCommon(dto, tecnico);
        return dto;
    }

    private static void FillCommon(TecnicoListDto dto, Tecnico tecnico)
    {
        dto.IdTecnico = tecnico.IdTecnico;
        dto.NombreCompleto = tecnico.NombreCompleto;
        dto.Identificacion = tecnico.Identificacion;
        dto.Disponibilidad = tecnico.Disponibilidad;
        dto.Activo = tecnico.Activo;
        dto.TarifaPorHora = tecnico.TarifaPorHora;
    }

    private static int Antiguedad(DateTime desde)
    {
        var today = DateTime.UtcNow.Date;
        int years = today.Year - desde.Year;
        if (desde.Date > today.AddYears(-years)) years--;
        return Math.Max(0, years);
    }
}
