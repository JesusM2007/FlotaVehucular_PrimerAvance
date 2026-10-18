using FlotaVehicular.Application.DTO;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Domain.Queries;

namespace FlotaVehicular.Application.Mapper;

public static class CategoriaActivoMapper
{
    public static CategoriaActivo ToEntity(CategoriaActivoCreateDto dto) => new()
    {
        Nombre = dto.Nombre.Trim(),
        Descripcion = dto.Descripcion?.Trim(),
        IntervaloKm = dto.IntervaloKm,
        IntervaloDias = dto.IntervaloDias
    };

    public static CategoriaActivoListDto ToListDto(CategoriaActivoConsulta consulta) => new()
    {
        IdCategoria = consulta.Categoria.IdCategoria,
        Nombre = consulta.Categoria.Nombre,
        IntervaloKm = consulta.Categoria.IntervaloKm,
        IntervaloDias = consulta.Categoria.IntervaloDias,
        CantidadVehiculos = consulta.CantidadVehiculos
    };

    public static CategoriaActivoDetailDto ToDetailDto(CategoriaActivoConsulta consulta) => new()
    {
        IdCategoria = consulta.Categoria.IdCategoria,
        Nombre = consulta.Categoria.Nombre,
        Descripcion = consulta.Categoria.Descripcion,
        IntervaloKm = consulta.Categoria.IntervaloKm,
        IntervaloDias = consulta.Categoria.IntervaloDias,
        CantidadVehiculos = consulta.CantidadVehiculos,
        Vehiculos = consulta.Categoria.Vehiculos.OrderBy(v => v.Codigo)
            .Select(v => new CategoriaActivoVehiculoDto
            {
                IdVehiculo = v.IdVehiculo,
                Codigo = v.Codigo,
                // Nombre visible a partir de los atributos actuales de la flota.
                Nombre = $"{v.Marca} {v.Modelo} ({v.Placa})",
                Estado = v.Estado
            }).ToList()
    };
}
