using FlotaVehicular.Domain.Entities;

namespace FlotaVehicular.Domain.Queries;

// Resultado de lectura: el conteo se calcula en SQL, no se persiste como columna.
public sealed class EspecialidadConsulta
{
    public Especialidad Especialidad { get; init; } = null!;
    public int CantidadTecnicos { get; init; }
}
