using FlotaVehicular.Domain.Entities;

namespace FlotaVehicular.Domain.Queries;

// Resultado de lectura: el conteo se calcula en SQL, no se persiste como columna.
public sealed class TecnicoConsulta
{
    public Tecnico Tecnico { get; init; } = null!;
    public int CantidadEspecialidades { get; init; }
}
