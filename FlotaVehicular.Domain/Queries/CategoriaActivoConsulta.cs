using FlotaVehicular.Domain.Entities;

namespace FlotaVehicular.Domain.Queries;

// Resultado de lectura: el conteo se calcula en SQL, no se persiste como columna.
public sealed class CategoriaActivoConsulta
{
    public CategoriaActivo Categoria { get; init; } = null!;
    public int CantidadVehiculos { get; init; }
}
