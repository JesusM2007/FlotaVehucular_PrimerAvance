using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FlotaVehicular.Application.DTO;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class VehiculoCreateDto : IValidatableObject
{
    [Required(ErrorMessage = "El código es obligatorio.")]
    [RegularExpression(@"^[A-Za-z]{2,5}-[0-9]{3,8}$", ErrorMessage = "Use un prefijo de 2 a 5 letras y de 3 a 8 números, por ejemplo VEH-0001.")]
    public string Codigo { get; set; } = string.Empty;
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(150, ErrorMessage = "El nombre admite hasta 150 caracteres.")] public string Nombre { get; set; } = string.Empty;
    [Required(ErrorMessage = "La placa es obligatoria."), RegularExpression(@"^[A-Za-z0-9-]{1,10}$", ErrorMessage = "La placa admite hasta 10 letras, números o guiones.")]
    public string Placa { get; set; } = string.Empty;
    [Required(ErrorMessage = "La marca es obligatoria."), StringLength(50, ErrorMessage = "La marca admite hasta 50 caracteres.")] public string Marca { get; set; } = string.Empty;
    [Required(ErrorMessage = "El modelo es obligatorio."), StringLength(50, ErrorMessage = "El modelo admite hasta 50 caracteres.")] public string Modelo { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "La categoría debe ser un identificador positivo.")] public int IdCategoria { get; set; }
    [Range(1900, 9999, ErrorMessage = "El año debe ser igual o mayor a 1900.")] public int Anio { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "El kilometraje actual no puede ser negativo.")] public int KilometrajeActual { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "El kilometraje de mantenimiento no puede ser negativo.")] public int UltimoKilometrajeMantenimiento { get; set; }
    [Required(ErrorMessage = "La criticidad es obligatoria."), RegularExpression("^(Baja|Media|Alta|Crítica)$", ErrorMessage = "La criticidad debe ser Baja, Media, Alta o Crítica.")]
    public string Criticidad { get; set; } = string.Empty;
    [StringLength(250, ErrorMessage = "La descripción admite hasta 250 caracteres.")] public string? Descripcion { get; set; }
    [DataType(DataType.Date)] public DateTime FechaAdquisicion { get; set; }
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true, ErrorMessage = "El valor de referencia debe estar entre 0 y 9999999999999999.99.")]
    public decimal ValorReferencia { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Anio > DateTime.UtcNow.Year + 1)
            yield return new("El año no puede superar el próximo año.", [nameof(Anio)]);
        if (FechaAdquisicion == default || FechaAdquisicion.Date > DateTime.UtcNow.Date)
            yield return new("La fecha de adquisición debe ser válida y no futura.", [nameof(FechaAdquisicion)]);
        if (UltimoKilometrajeMantenimiento > KilometrajeActual)
            yield return new("El último mantenimiento no puede superar el kilometraje actual.", [nameof(UltimoKilometrajeMantenimiento)]);
        if (decimal.Round(ValorReferencia, 2) != ValorReferencia)
            yield return new("El valor de referencia admite como máximo dos decimales.", [nameof(ValorReferencia)]);
    }
}

public sealed class VehiculoUpdateDto : VehiculoCreateDto { }

public sealed class VehiculoFiltroDto
{
    [Range(1, int.MaxValue, ErrorMessage = "La categoría debe ser un identificador positivo.")] public int? IdCategoria { get; set; }
    [RegularExpression("^(Operativo|En Mantenimiento|Fuera de Servicio|Dado de Baja)$", ErrorMessage = "El estado no es válido.")]
    public string? Estado { get; set; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class VehiculoEstadoDto
{
    [Required(ErrorMessage = "El estado es obligatorio."), RegularExpression("^(Fuera de Servicio|Dado de Baja)$", ErrorMessage = "Solo se permite Fuera de Servicio o Dado de Baja.")]
    public string Estado { get; set; } = string.Empty;
}

public class VehiculoListDto
{
    public int IdVehiculo { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Placa { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public int IdCategoria { get; set; }
    public string NombreCategoria { get; set; } = string.Empty;
    public int AntiguedadAnios { get; set; }
    public int CantidadOrdenes { get; set; }
    public string? ImagenUrl { get; set; }
}

public sealed class VehiculoDetailDto : VehiculoListDto
{
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Anio { get; set; }
    public int KilometrajeActual { get; set; }
    public int UltimoKilometrajeMantenimiento { get; set; }
    public string Criticidad { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaAdquisicion { get; set; }
    public decimal ValorReferencia { get; set; }
    public VehiculoCategoriaDto Categoria { get; set; } = new();
    public List<VehiculoOrdenDto> Ordenes { get; set; } = new();
}

public sealed record VehiculoCategoriaDto
{
    public int IdCategoria { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public int IntervaloKm { get; init; }
    public int IntervaloDias { get; init; }
}

public sealed record VehiculoOrdenDto(int IdOrden, string NumeroOrden, DateTime FechaSolicitud,
    string TipoMantenimiento, string Prioridad, string EstadoActual);
