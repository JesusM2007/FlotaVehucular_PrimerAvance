namespace FlotaVehicular.Domain.Entities;

public record class HistorialEstadoOrden
{
    public int IdHistorial { get; set; }
    public int IdOrden { get; set; }
    public string EstadoAnterior { get; set; } = null!;
    public string EstadoNuevo { get; set; } = null!;
    public DateTime FechaCambio { get; set; }
    public string UsuarioResponsable { get; set; } = null!;
    public string? Observacion { get; set; }

    public OrdenMantenimiento Orden { get; set; } = null!;
}
