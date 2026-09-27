namespace FlotaVehicular.Domain.Entities;

public record class CategoriaActivo
{
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public int IntervaloKm { get; set; }
    public int IntervaloDias { get; set; }

    public ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
}
