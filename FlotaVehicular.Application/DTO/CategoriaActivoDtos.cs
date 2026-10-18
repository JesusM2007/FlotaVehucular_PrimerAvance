using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace FlotaVehicular.Application.DTO
{
    [JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
    public class CategoriaActivoCreateDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(80, ErrorMessage = "El nombre no puede superar 80 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "La descripción no puede superar 250 caracteres")]
        public string? Descripcion { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El intervalo de kilometraje debe ser mayor a cero")]
        public int IntervaloKm { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El intervalo de días debe ser mayor a cero")]
        public int IntervaloDias { get; set; }
    }

    public class CategoriaActivoUpdateDto : CategoriaActivoCreateDto 
    {
    }

    public class CategoriaActivoListDto
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int IntervaloKm { get; set; }
        public int IntervaloDias { get; set; }
        public int CantidadVehiculos { get; set; }
    }

    public class CategoriaActivoDetailDto
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int IntervaloKm { get; set; }
        public int IntervaloDias { get; set; }
        public int CantidadVehiculos { get; set; }
        public List<CategoriaActivoVehiculoDto> Vehiculos { get; set; } = new();
    }

    public class CategoriaActivoVehiculoDto
    {
        public int IdVehiculo { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
    }
}
