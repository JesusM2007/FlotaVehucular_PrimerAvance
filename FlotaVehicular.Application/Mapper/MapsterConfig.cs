using FlotaVehicular.Application.DTO;
using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.Entities;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Application.Mapper
{
    public static class MapsterConfig
    {

        public static int CalcularAntiguedad(DateTime fechaDesde)
        {
            var hoy = DateTime.Today;

            int anios = hoy.Year - fechaDesde.Year;

            if (fechaDesde.Date > hoy.AddYears(-anios))
                anios--;

            return anios;
        }
        public static void RegisterMaps()
        {
            // Categoría → DTO de lista
            TypeAdapterConfig<CategoriaActivo, CategoriaActivoListDto>
                .NewConfig()
                .Map(dest => dest.CantidadVehiculos,
                     src => src.Vehiculos.Count);

            // Categoría → DTO de detalle
            TypeAdapterConfig<CategoriaActivo, CategoriaActivoDetailDto>
                .NewConfig()
                .Map(dest => dest.CantidadVehiculos,
                     src => src.Vehiculos.Count)
                .Map(dest => dest.Vehiculos,
                     src => src.Vehiculos);

            // DTO de creación → Categoría
            TypeAdapterConfig<CategoriaActivoCreateDto, CategoriaActivo>
                .NewConfig()
                .Ignore(dest => dest.IdCategoria)
                .Ignore(dest => dest.Vehiculos);

            // DTO de actualización → Categoría
            TypeAdapterConfig<CategoriaActivoUpdateDto, CategoriaActivo>
                .NewConfig()
                .Ignore(dest => dest.IdCategoria)
                .Ignore(dest => dest.Vehiculos);


            // Especialidad a DTO de lista
            TypeAdapterConfig<Especialidad, EspecialidadListDto>
                .NewConfig()
                .Map(dest => dest.CantidadTecnicos,
                     src => src.TecnicoEspecialidades.Count);

            // Especialidad a DTO de detalle
            TypeAdapterConfig<Especialidad, EspecialidadDetailDto>
                .NewConfig()
                .Map(dest => dest.CantidadTecnicos,
                     src => src.TecnicoEspecialidades.Count)
                .Map(dest => dest.Tecnicos,
                     src => src.TecnicoEspecialidades.Select(te =>
                         new EspecialidadTecnicoDto
                         {
                             IdTecnico = te.IdTecnico,
                             NombreCompleto = te.Tecnico.NombreCompleto,
                             NivelCertificacion = te.NivelCertificacion,
                             Disponibilidad = te.Tecnico.Disponibilidad
                         }).ToList());

            // DTO de creación a entidad
            TypeAdapterConfig<EspecialidadCreateDto, Especialidad>
                .NewConfig()
                .Ignore(dest => dest.IdEspecialidad)
                .Ignore(dest => dest.TecnicoEspecialidades);

            // DTO de actualización a entidad
            TypeAdapterConfig<EspecialidadUpdateDto, Especialidad>
                .NewConfig()
                .Ignore(dest => dest.IdEspecialidad)
                .Ignore(dest => dest.TecnicoEspecialidades);


            // Tecnico -> TecnicoListDto
            TypeAdapterConfig<Tecnico, TecnicoListDto>
                .NewConfig()
                .Map(dest => dest.CantidadEspecialidades,
                     src => src.TecnicoEspecialidades.Count);

            // Tecnico -> TecnicoDetailDto
            TypeAdapterConfig<Tecnico, TecnicoDetailDto>
                .NewConfig()
                .Map(dest => dest.CantidadEspecialidades,
                     src => src.TecnicoEspecialidades.Count)
                .Map(dest => dest.Especialidades,
                     src => src.TecnicoEspecialidades);

            // TecnicoEspecialidad -> TecnicoEspecialidadDto
            TypeAdapterConfig<TecnicoEspecialidad, TecnicoEspecialidadDto>
                .NewConfig()
                .Map(dest => dest.Nombre,
                     src => src.Especialidad.Nombre)
                .Map(dest => dest.AntiguedadAnios,
                     src => CalcularAntiguedad(src.FechaDesde));

            // TecnicoCreateDto -> Tecnico
            TypeAdapterConfig<TecnicoCreateDto, Tecnico>
                .NewConfig()
                .Ignore(dest => dest.IdTecnico)
                .Ignore(dest => dest.TecnicoEspecialidades)
                .Ignore(dest => dest.Asignaciones);

            // TecnicoUpdateDto -> Tecnico
            TypeAdapterConfig<TecnicoUpdateDto, Tecnico>
                .NewConfig()
                .Ignore(dest => dest.IdTecnico)
                .Ignore(dest => dest.TecnicoEspecialidades)
                .Ignore(dest => dest.Asignaciones);

        }
    }
}
