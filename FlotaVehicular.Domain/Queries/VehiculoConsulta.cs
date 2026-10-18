using FlotaVehicular.Domain.Entities;

namespace FlotaVehicular.Domain.Queries;

public sealed class VehiculoConsulta
{
    public Vehiculo Vehiculo { get; init; } = null!;
    public int CantidadOrdenes { get; init; }
}
