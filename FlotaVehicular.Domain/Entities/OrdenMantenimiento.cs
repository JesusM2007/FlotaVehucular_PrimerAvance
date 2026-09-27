namespace FlotaVehicular.Domain.Entities;

public record class OrdenMantenimiento
{
    public int IdOrden { get; set; }
    public string NumeroOrden { get; set; } = null!;
    public int IdVehiculo { get; set; }
    public string TipoMantenimiento { get; set; } = null!;
    public DateTime FechaSolicitud { get; set; }
    public DateTime? FechaProgramada { get; set; }
    public DateTime? FechaCierre { get; set; }
    public string Prioridad { get; set; } = null!;
    public decimal CostoTotal { get; set; }
    public string EstadoActual { get; set; } = null!;
    public string? Motivo { get; set; }

    public Vehiculo Vehiculo { get; set; } = null!;
    public ICollection<DetalleRepuesto> Detalles { get; set; } = new List<DetalleRepuesto>();
    public ICollection<AsignacionTecnico> Asignaciones { get; set; } = new List<AsignacionTecnico>();
    public ICollection<HistorialEstadoOrden> HistorialEstados { get; set; } = new List<HistorialEstadoOrden>();
}
