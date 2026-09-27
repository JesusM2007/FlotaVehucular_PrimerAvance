namespace FlotaVehicular.Domain.Entities;

public record class AsignacionTecnico
{
    public int IdAsignacion { get; set; }
    public int IdOrden { get; set; }
    public int IdTecnico { get; set; }
    public decimal HorasTrabajadas { get; set; }
    public DateTime FechaAsignacion { get; set; }

    public OrdenMantenimiento Orden { get; set; } = null!;
    public Tecnico Tecnico { get; set; } = null!;
}
