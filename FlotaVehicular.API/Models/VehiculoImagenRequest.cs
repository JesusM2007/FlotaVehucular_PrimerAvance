using System.ComponentModel.DataAnnotations;
namespace FlotaVehicular.API.Models;

public sealed class VehiculoImagenRequest
{
    [Required(ErrorMessage = "Debe adjuntar una imagen en el campo Archivo.")]
    public IFormFile Archivo { get; set; } = null!;
}
