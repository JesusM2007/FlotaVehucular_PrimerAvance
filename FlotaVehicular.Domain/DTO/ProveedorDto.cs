using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FlotaVehicular.Domain.DTO;

    public class ProveedorDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Contacto { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }

        [StringLength(250)]
        public string? CondicionesGenerales { get; set; }
    }

    public class ProveedorUpdateDto : ProveedorDto
    {
        public bool Activo { get; set; } = true;
    }

    public class ProveedorListDto
    {
        public int IdProveedor { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Contacto { get; set; }
        public bool Activo { get; set; }
    }
    public class ProveedorDetailDto : ProveedorListDto
    {
        public string? Direccion { get; set; }
        public string? CondicionesGenerales { get; set; }
    }

