using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization.Metadata;

namespace FlotaVehicular.Domain.DTO
{
    public class CategoriaActivoCreateDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El intervalo de kilometraje debe ser mayor a cero")]
        public int Intervalokm { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El intervalo de dias no puede ser negativo")]
        public int Intervalodias { get; set; }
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
    }

    public class CategoriaActivoDetailDto
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int IntervaloKm { get; set; }
        public int IntervaloDias { get; set; }
    }
}
