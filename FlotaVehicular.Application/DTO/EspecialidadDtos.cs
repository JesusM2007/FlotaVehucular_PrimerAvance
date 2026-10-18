using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FlotaVehicular.Application.DTO;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class EspecialidadCreateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80, ErrorMessage = "El nombre admite hasta 80 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "La descripción admite hasta 250 caracteres.")]
    public string? Descripcion { get; set; }
}

public sealed class EspecialidadUpdateDto : EspecialidadCreateDto { }

public class EspecialidadListDto
{
    public int IdEspecialidad { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int CantidadTecnicos { get; set; }
}

public sealed class EspecialidadDetailDto : EspecialidadListDto
{
    public string? Descripcion { get; set; }
    public List<EspecialidadTecnicoDto> Tecnicos { get; set; } = new();
}

public sealed class EspecialidadTecnicoDto
{
    public int IdTecnico { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string NivelCertificacion { get; set; } = string.Empty;
    public bool Disponibilidad { get; set; }
}
