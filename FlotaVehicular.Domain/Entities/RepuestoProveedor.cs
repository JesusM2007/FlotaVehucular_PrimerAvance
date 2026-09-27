namespace FlotaVehicular.Domain.Entities;

public record class RepuestoProveedor
{
    public int IdRepuesto { get; set; }
    public int IdProveedor { get; set; }
    public decimal PrecioOfrecido { get; set; }
    public int TiempoEntregaDias { get; set; }

    public Repuesto Repuesto { get; set; } = null!;
    public Proveedor Proveedor { get; set; } = null!;
}
