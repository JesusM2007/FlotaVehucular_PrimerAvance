namespace FlotaVehicular.Domain.Entities;

public record class HistorialEstadoActivo
{
    public int IdHistorial { get; set; }
    public int IdVehiculo { get; set; }
    public string EstadoAnterior { get; set; } = null!;
    public string EstadoNuevo { get; set; } = null!;
    public DateTime FechaCambio { get; set; }
    public string UsuarioResponsable { get; set; } = null!;
    public string? Observacion { get; set; }

    public Vehiculo Vehiculo { get; set; } = null!;
}
