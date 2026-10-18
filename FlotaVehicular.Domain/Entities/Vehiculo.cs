namespace FlotaVehicular.Domain.Entities;

public record class Vehiculo
{
    public int IdVehiculo { get; set; }
    public int IdCategoria { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = string.Empty;
    public string Placa { get; set; } = null!;
    public string Marca { get; set; } = null!;
    public string Modelo { get; set; } = null!;
    public int Anio { get; set; }
    public int KilometrajeActual { get; set; }
    public int UltimoKilometrajeMantenimiento { get; set; }
    public string Criticidad { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public string? Descripcion { get; set; }
    public DateTime FechaAdquisicion { get; set; }
    public decimal ValorReferencia { get; set; }
    public string? Imagen { get; set; }
    public bool Activo { get; set; } = true;
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public CategoriaActivo Categoria { get; set; } = null!;
    public ICollection<OrdenMantenimiento> Ordenes { get; set; } = new List<OrdenMantenimiento>();
    public ICollection<HistorialEstadoActivo> HistorialEstados { get; set; } = new List<HistorialEstadoActivo>();
}
