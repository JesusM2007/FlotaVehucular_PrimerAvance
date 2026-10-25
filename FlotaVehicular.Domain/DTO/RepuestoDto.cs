using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FlotaVehicular.Domain.DTO
{
    public class RepuestoDto
    {
        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La unidad de medida es obligatoria.")]
        [StringLength(20)]
        public string UnidadMedida { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "El stock actual no puede ser negativo.")]
        public int StockActual { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo.")]
        public int StockMinimo { get; set; }

        public List<RepuestoProveedorDto> Proveedores { get; set; } = new();
    }

    public  class RepuestoUpdateDto : RepuestoDto;

    public  class RepuestoListDto
    {
        public int IdRepuesto { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public bool StockBajo { get; set; }
        public int FaltanteStockMinimo { get; set; }
        public int CantidadProveedores { get; set; }
        public bool Activo { get; set; }
    }

    public  class RepuestoDetailDto : RepuestoListDto
    {
        public List<OfertaProveedorListDto> Proveedores { get; set; } = new();
    }
}
