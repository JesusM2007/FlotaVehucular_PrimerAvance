using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FlotaVehicular.Domain.DTO
{
    public class RepuestoProveedorDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un proveedor válido.")]
        public int IdProveedor { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99",
            ErrorMessage = "El precio no puede ser negativo.")]
        public decimal PrecioOfrecido { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Los días de entrega no pueden ser negativos.")]
        public int TiempoEntregaDias { get; set; }
    }

    public record class OfertaProveedorListDto
    {
        public int IdProveedor { get; set; }
        public string NombreProveedor { get; set; } = string.Empty;
        public decimal PrecioOfrecido { get; set; }
        public int TiempoEntregaDias { get; set; }
    }
}
