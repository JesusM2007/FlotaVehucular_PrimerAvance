using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FlotaVehicular.Application.DTO;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class TecnicoCreateDto
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre completo admite hasta 100 caracteres.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "La identificación es obligatoria.")]
    [RegularExpression(@"^[A-Za-z0-9-]{5,20}$", ErrorMessage = "La identificación admite de 5 a 20 letras, números o guiones.")]
    public string Identificacion { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "El contacto admite hasta 100 caracteres.")]
    public string? Contacto { get; set; }

    public bool Disponibilidad { get; set; } = true;

    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true, ErrorMessage = "La tarifa por hora debe estar entre 0 y 9999999999999999.99.")]
    public decimal TarifaPorHora { get; set; }
}

public sealed class TecnicoUpdateDto : TecnicoCreateDto { }

public sealed class TecnicoFiltroDto
{
    public bool? Disponibilidad { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La especialidad debe ser un identificador positivo.")]
    public int? IdEspecialidad { get; set; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class AsignarEspecialidadDto
{
    [Range(1, int.MaxValue, ErrorMessage = "La especialidad debe ser un identificador positivo.")]
    public int IdEspecialidad { get; set; }

    [Required(ErrorMessage = "El nivel de certificación es obligatorio.")]
    [StringLength(30, ErrorMessage = "El nivel de certificación admite hasta 30 caracteres.")]
    public string NivelCertificacion { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime FechaDesde { get; set; }
}

public class TecnicoListDto
{
    public int IdTecnico { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Identificacion { get; set; } = string.Empty;
    public bool Disponibilidad { get; set; }
    public bool Activo { get; set; }
    public decimal TarifaPorHora { get; set; }
    public int CantidadEspecialidades { get; set; }
}

public sealed class TecnicoDetailDto : TecnicoListDto
{
    public string? Contacto { get; set; }
    public List<TecnicoEspecialidadDto> Especialidades { get; set; } = new();
}

public sealed class TecnicoEspecialidadDto
{
    public int IdEspecialidad { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string NivelCertificacion { get; set; } = string.Empty;
    public DateTime FechaDesde { get; set; }
    public int AntiguedadAnios { get; set; }
}
