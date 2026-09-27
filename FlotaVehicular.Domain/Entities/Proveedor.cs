namespace FlotaVehicular.Domain.Entities;

public record class Proveedor
{
    public int IdProveedor { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Contacto { get; set; }
    public string? Direccion { get; set; }
    public string? CondicionesGenerales { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<RepuestoProveedor> RepuestoProveedores { get; set; } = new List<RepuestoProveedor>();
}
