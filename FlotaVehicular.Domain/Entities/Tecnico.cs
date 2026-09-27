namespace FlotaVehicular.Domain.Entities;

public record class Tecnico
{
    public int IdTecnico { get; set; }
    public string NombreCompleto { get; set; } = null!;
    public string Identificacion { get; set; } = null!;
    public string? Contacto { get; set; }
    public bool Disponibilidad { get; set; } = true;
    public decimal TarifaPorHora { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<TecnicoEspecialidad> TecnicoEspecialidades { get; set; } = new List<TecnicoEspecialidad>();
    public ICollection<AsignacionTecnico> Asignaciones { get; set; } = new List<AsignacionTecnico>();
}
