namespace FlotaVehicular.Domain.Entities;

public record class DetalleRepuesto
{
    public int IdOrden { get; set; }
    public int IdRepuesto { get; set; }
    public int Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal Subtotal { get; set; }

    public OrdenMantenimiento Orden { get; set; } = null!;
    public Repuesto Repuesto { get; set; } = null!;
}
