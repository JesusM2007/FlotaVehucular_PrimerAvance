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
            // VEHICULO - DTO LISTA
            TypeAdapterConfig<Vehiculo, VehiculoListDto>
                .NewConfig()
                .Map(dest => dest.NombreCategoria,
                     src => src.Categoria.Nombre)
                .Map(dest => dest.AntiguedadAnios,
                     src => CalcularAntiguedad(src.FechaAdquisicion))
                .Map(dest => dest.CantidadOrdenes,
                     src => src.Ordenes.Count)
                .Map(dest => dest.ImagenUrl,
                     src => string.IsNullOrEmpty(src.Imagen)
                         ? null
                         : "/imagenes/vehiculos/" + src.Imagen);

            // VEHICULO - DTO DETALLE
            TypeAdapterConfig<Vehiculo, VehiculoDetailDto>
                .NewConfig()
                .Map(dest => dest.NombreCategoria,
                     src => src.Categoria.Nombre)
                .Map(dest => dest.AntiguedadAnios,
                     src => CalcularAntiguedad(src.FechaAdquisicion))
                .Map(dest => dest.CantidadOrdenes,
                     src => src.Ordenes.Count)
                .Map(dest => dest.ImagenUrl,
                     src => string.IsNullOrEmpty(src.Imagen)
                         ? null
                         : "/imagenes/vehiculos/" + src.Imagen)
                .Map(dest => dest.Categoria,
                     src => new VehiculoCategoriaDto
                     {
                         IdCategoria = src.Categoria.IdCategoria,
                         Nombre = src.Categoria.Nombre,
                         IntervaloKm = src.Categoria.IntervaloKm,
                         IntervaloDias = src.Categoria.IntervaloDias
                     })
                .Map(dest => dest.Ordenes,
                     src => src.Ordenes
                         .OrderBy(o => o.FechaSolicitud)
                         .Select(o => new VehiculoOrdenDto(
                             o.IdOrden,
                             o.NumeroOrden,
                             o.FechaSolicitud,
                             o.TipoMantenimiento,
                             o.Prioridad,
                             o.EstadoActual))
                         .ToList());

            // DTO CREATE - ENTIDAD
            TypeAdapterConfig<VehiculoCreateDto, Vehiculo>
                .NewConfig()
                .Ignore(dest => dest.IdVehiculo,
                        dest => dest.Estado,
                        dest => dest.Activo,
                        dest => dest.Imagen,
                        dest => dest.RowVersion,
                        dest => dest.Categoria,
                        dest => dest.Ordenes,
                        dest => dest.HistorialEstados);

            // DTO UPDATE - ENTIDAD
            TypeAdapterConfig<VehiculoUpdateDto, Vehiculo>
                .NewConfig()
                .Ignore(dest => dest.IdVehiculo,
                        dest => dest.Estado,
                        dest => dest.Activo,
                        dest => dest.Imagen,
                        dest => dest.RowVersion,
                        dest => dest.Categoria,
                        dest => dest.Ordenes,
                        dest => dest.HistorialEstados);


            // PROVEEDOR

            TypeAdapterConfig<ProveedorDto, Proveedor>
                .NewConfig()
                .Ignore(dest => dest.IdProveedor)
                .Ignore(dest => dest.Activo)
                .Ignore(dest => dest.RepuestoProveedores);

            TypeAdapterConfig<ProveedorUpdateDto, Proveedor>
                .NewConfig()
                .Ignore(dest => dest.IdProveedor)
                .Ignore(dest => dest.RepuestoProveedores);


            // REPUESTO - LIST DTO
            TypeAdapterConfig<Repuesto, RepuestoListDto>
                .NewConfig()
                .Map(dest => dest.StockBajo,
                     src => src.StockActual < src.StockMinimo)
                .Map(dest => dest.FaltanteStockMinimo,
                     src => Math.Max(0, src.StockMinimo - src.StockActual))
                .Map(dest => dest.CantidadProveedores,
                     src => src.RepuestoProveedores.Count);

            // REPUESTO PROVEEDOR - DTO
            TypeAdapterConfig<RepuestoProveedor, OfertaProveedorListDto>
                .NewConfig()
                .Map(dest => dest.NombreProveedor,
                     src => src.Proveedor.Nombre);

            // REPUESTO - DETAIL DTO
            TypeAdapterConfig<Repuesto, RepuestoDetailDto>
                .NewConfig()
                .Map(dest => dest.StockBajo,
                     src => src.StockActual < src.StockMinimo)
                .Map(dest => dest.FaltanteStockMinimo,
                     src => Math.Max(0, src.StockMinimo - src.StockActual))
                .Map(dest => dest.CantidadProveedores,
                     src => src.RepuestoProveedores.Count)
                .Map(dest => dest.Proveedores,
                     src => src.RepuestoProveedores);

            // CREATE DTO - REPUESTO
            TypeAdapterConfig<RepuestoDto, Repuesto>
                .NewConfig()
                .Ignore(dest => dest.IdRepuesto,
                        dest => dest.Activo,
                        dest => dest.RepuestoProveedores,
                        dest => dest.Detalles);

            // UPDATE DTO - REPUESTO
            TypeAdapterConfig<RepuestoUpdateDto, Repuesto>
                .NewConfig()
                .Ignore(dest => dest.IdRepuesto,
                        dest => dest.Activo,
                        dest => dest.RepuestoProveedores,
                        dest => dest.Detalles);

            // ENTIDAD A DTO DE LISTA
            TypeAdapterConfig<OrdenMantenimiento, OrdenMantenimientoListDto>
                .NewConfig()
                .Map(dest => dest.NombreVehiculo,
                     src => src.Vehiculo.Nombre)
                .Map(dest => dest.CodigoVehiculo,
                     src => src.Vehiculo.Codigo)
                .Map(dest => dest.DiasTranscurridos,
                     src => Math.Max(0, (DateTime.Today - src.FechaSolicitud.Date).Days));

            // ENTIDAD A DTO DE DETALLE
            TypeAdapterConfig<OrdenMantenimiento, OrdenMantenimientoDetailDto>
                .NewConfig()
                .Map(dest => dest.NombreVehiculo,
                     src => src.Vehiculo.Nombre)
                .Map(dest => dest.CodigoVehiculo,
                     src => src.Vehiculo.Codigo)
                .Map(dest => dest.DiasTranscurridos,
                     src => Math.Max(0, (DateTime.Today - src.FechaSolicitud.Date).Days))
                .Map(dest => dest.Vehiculo,
                     src => new OrdenVehiculoDto
                     {
                         IdVehiculo = src.Vehiculo.IdVehiculo,
                         Codigo = src.Vehiculo.Codigo,
                         Nombre = src.Vehiculo.Nombre,
                         Estado = src.Vehiculo.Estado,
                         NombreCategoria = src.Vehiculo.Categoria.Nombre
                     });

            // DTO CREATE A ENTIDAD
            TypeAdapterConfig<OrdenMantenimientoDto, OrdenMantenimiento>
                .NewConfig()
                .Ignore(dest => dest.IdOrden,
                        dest => dest.NumeroOrden,
                        dest => dest.FechaSolicitud,
                        dest => dest.FechaProgramada,
                        dest => dest.FechaCierre,
                        dest => dest.CostoTotal,
                        dest => dest.EstadoActual,
                        dest => dest.Vehiculo,
                        dest => dest.Detalles,
                        dest => dest.Asignaciones,
                        dest => dest.HistorialEstados);

        }
    }
}
