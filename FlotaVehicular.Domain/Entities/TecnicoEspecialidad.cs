namespace FlotaVehicular.Domain.Entities;

public record class TecnicoEspecialidad
{
    public int IdTecnico { get; set; }
    public int IdEspecialidad { get; set; }
    public string NivelCertificacion { get; set; } = null!;
    public DateTime FechaDesde { get; set; }

    public Tecnico Tecnico { get; set; } = null!;
    public Especialidad Especialidad { get; set; } = null!;
}
