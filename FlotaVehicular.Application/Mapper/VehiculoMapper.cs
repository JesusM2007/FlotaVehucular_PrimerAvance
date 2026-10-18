using FlotaVehicular.Application.DTO;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;
namespace FlotaVehicular.Application.Mapper;

public static class VehiculoMapper
{
    public static void Apply(VehiculoCreateDto dto, Vehiculo entity)
    {
        entity.Codigo = dto.Codigo.Trim().ToUpperInvariant();
        entity.Nombre = dto.Nombre.Trim();
        entity.Placa = dto.Placa.Trim().ToUpperInvariant();
        entity.Marca = dto.Marca.Trim();
        entity.Modelo = dto.Modelo.Trim();
        entity.IdCategoria = dto.IdCategoria;
        entity.Anio = dto.Anio;
        entity.KilometrajeActual = dto.KilometrajeActual;
        entity.UltimoKilometrajeMantenimiento = dto.UltimoKilometrajeMantenimiento;
        entity.Criticidad = dto.Criticidad;
        entity.Descripcion = dto.Descripcion?.Trim();
        entity.FechaAdquisicion = dto.FechaAdquisicion.Date;
        entity.ValorReferencia = dto.ValorReferencia;
    }

    public static VehiculoListDto ToList(VehiculoConsulta query)
    {
        var dto = new VehiculoListDto();
        FillCommon(dto, query);
        return dto;
    }

    public static VehiculoDetailDto ToDetail(VehiculoConsulta query)
    {
        var v = query.Vehiculo;
        var dto = new VehiculoDetailDto
        {
            Marca = v.Marca, Modelo = v.Modelo, Anio = v.Anio,
            KilometrajeActual = v.KilometrajeActual, UltimoKilometrajeMantenimiento = v.UltimoKilometrajeMantenimiento,
            Criticidad = v.Criticidad, Descripcion = v.Descripcion,
            FechaAdquisicion = v.FechaAdquisicion, ValorReferencia = v.ValorReferencia,
            Categoria = new VehiculoCategoriaDto
            {
                IdCategoria = v.IdCategoria, Nombre = v.Categoria.Nombre,
                IntervaloKm = v.Categoria.IntervaloKm, IntervaloDias = v.Categoria.IntervaloDias
            },
            Ordenes = v.Ordenes.OrderByDescending(o => o.FechaSolicitud).ThenBy(o => o.IdOrden)
                .Select(o => new VehiculoOrdenDto(o.IdOrden, o.NumeroOrden, o.FechaSolicitud,
                    o.TipoMantenimiento, o.Prioridad, o.EstadoActual)).ToList()
        };
        FillCommon(dto, query);
        return dto;
    }

    private static void FillCommon(VehiculoListDto dto, VehiculoConsulta query)
    {
        var v = query.Vehiculo;
        var today = DateTime.UtcNow.Date;
        int years = today.Year - v.FechaAdquisicion.Year;
        if (v.FechaAdquisicion.Date > today.AddYears(-years)) years--;
        dto.IdVehiculo = v.IdVehiculo;
        dto.Codigo = v.Codigo;
        dto.Nombre = v.Nombre;
        dto.Placa = v.Placa;
        dto.Estado = v.Estado;
        dto.Activo = v.Activo;
        dto.IdCategoria = v.IdCategoria;
        dto.NombreCategoria = v.Categoria.Nombre;
        dto.AntiguedadAnios = Math.Max(0, years);
        dto.CantidadOrdenes = query.CantidadOrdenes;
        dto.ImagenUrl = string.IsNullOrWhiteSpace(v.Imagen) ? null : "/imagenes/vehiculos/" + Uri.EscapeDataString(v.Imagen);
    }
}
