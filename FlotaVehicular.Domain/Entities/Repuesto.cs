namespace FlotaVehicular.Domain.Entities;

public record class Repuesto
{
    public int IdRepuesto { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string UnidadMedida { get; set; } = null!;
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<RepuestoProveedor> RepuestoProveedores { get; set; } = new List<RepuestoProveedor>();
    public ICollection<DetalleRepuesto> Detalles { get; set; } = new List<DetalleRepuesto>();
}
