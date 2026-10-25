    using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FlotaVehicular.Domain.DTO;

    public class OrdenMantenimientoDto
    {
        [Range(1, int.MaxValue,
        ErrorMessage = "Debe indicar un vehículo válido.")]
        public int IdVehiculo { get; set; }

        [Required(ErrorMessage = "El tipo de mantenimiento es obligatorio.")]
        [StringLength(30)]
        public string TipoMantenimiento { get; set; } = string.Empty;

        [Required(ErrorMessage = "La prioridad es obligatoria.")]
        [StringLength(20)]
        public string Prioridad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El motivo es obligatorio.")]
        [StringLength(250)]
        public string Motivo { get; set; } = string.Empty;
    }

    public class OrdenMantenimientoListDto
    {
        public int IdOrden { get; set; }
        public string NumeroOrden { get; set; } = string.Empty;

        public int IdVehiculo { get; set; }
        public string CodigoVehiculo { get; set; } = string.Empty;
        public string NombreVehiculo { get; set; } = string.Empty;
        public int DiasTranscurridos { get; set; }

        public string TipoMantenimiento { get; set; } = string.Empty;
        public DateTime FechaSolicitud { get; set; }
        public string Prioridad { get; set; } = string.Empty;
        public string EstadoActual { get; set; } = string.Empty;
    }

    public class OrdenMantenimientoDetailDto : OrdenMantenimientoListDto
    {
        public DateTime? FechaProgramada { get; set; }
        public DateTime? FechaCierre { get; set; }

        public decimal CostoTotal { get; set; }
        public string? Motivo { get; set; }
        public OrdenVehiculoDto Vehiculo { get; set; } = new();
    }

    public sealed class OrdenVehiculoDto
    {
        public int IdVehiculo { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string NombreCategoria { get; set; } = string.Empty;
    }
