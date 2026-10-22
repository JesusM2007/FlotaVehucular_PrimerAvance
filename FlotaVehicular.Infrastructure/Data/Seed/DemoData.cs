using FlotaVehicular.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Data.Seed;
public static class DemoData
{
    public static List<CategoriaActivo> Categorias() =>
    [
        new() { Nombre = "Demo - Camiones", Descripcion = "Transporte de carga pesada", IntervaloKm = 12000, IntervaloDias = 180 },
        new() { Nombre = "Demo - Buses", Descripcion = "Transporte colectivo", IntervaloKm = 10000, IntervaloDias = 150 },
        new() { Nombre = "Demo - Microbuses", Descripcion = "Transporte de pasajeros", IntervaloKm = 9000, IntervaloDias = 180 },
        new() { Nombre = "Demo - Pickups", Descripcion = "Vehiculos de trabajo", IntervaloKm = 10000, IntervaloDias = 180 },
        new() { Nombre = "Demo - Furgones", Descripcion = "Transporte de mercaderia", IntervaloKm = 12000, IntervaloDias = 180 },
        new() { Nombre = "Demo - Paneles", Descripcion = "Distribucion urbana", IntervaloKm = 9000, IntervaloDias = 180 },
        new() { Nombre = "Demo - Vehiculos livianos", Descripcion = "Traslados administrativos", IntervaloKm = 8000, IntervaloDias = 180 },
        new() { Nombre = "Demo - Camionetas", Descripcion = "Transporte mixto", IntervaloKm = 10000, IntervaloDias = 180 },
        new() { Nombre = "Demo - Motocicletas", Descripcion = "Mensajeria", IntervaloKm = 5000, IntervaloDias = 120 },
        new() { Nombre = "Demo - Vehiculos de servicio", Descripcion = "Asistencia tecnica", IntervaloKm = 8000, IntervaloDias = 180 }
    ];

    public static List<Especialidad> Especialidades() =>
    [
        new() { Nombre = "Demo - Mecanica diesel", Descripcion = "Motores de trabajo pesado" },
        new() { Nombre = "Demo - Frenos", Descripcion = "Inspeccion y reparacion de frenos" },
        new() { Nombre = "Demo - Electricidad automotriz", Descripcion = "Sistemas electricos" },
        new() { Nombre = "Demo - Suspension", Descripcion = "Amortiguadores y suspension" },
        new() { Nombre = "Demo - Transmision", Descripcion = "Caja y sistema de transmision" },
        new() { Nombre = "Demo - Alineacion", Descripcion = "Alineacion y direccion" },
        new() { Nombre = "Demo - Aire acondicionado", Descripcion = "Climatizacion vehicular" },
        new() { Nombre = "Demo - Diagnostico electronico", Descripcion = "Diagnostico con escaner" },
        new() { Nombre = "Demo - Motor gasolina", Descripcion = "Mantenimiento de motores gasolina" },
        new() { Nombre = "Demo - Carroceria", Descripcion = "Reparacion de carroceria" }
    ];

    public static List<Tecnico> Tecnicos()
    {
        string[] nombres =
        [
            "Jesus Gonzalez", "Ana Madrigal", "Rosa Porras",
            "Dylan Rojas", "Cristian Sanchez", "Isaac Arcia",
            "Sebastian Castro", "Pedro Sanchez", "Yunith Madrigal",
            "Josue David"
        ];

        return Enumerable.Range(0, nombres.Length)
            .Select(i => new Tecnico
            {
                Identificacion = $"PRUEBA-{i + 1:000}",
                NombreCompleto = nombres[i],
                Contacto = $"8888-{1000 + i}",
                Disponibilidad = i != 4,
                TarifaPorHora = 4500m + (i * 300m),
                Activo = true
            }).ToList();
    }

    public static List<Proveedor> Proveedores()
    {
        string[] nombres =
        [
            "Demo - Autopartes Norte",
            "Demo - Frenos del Valle",
            "Demo - Repuestos Central",
            "Demo - Motores CR",
            "Demo - Suministros Diesel",
            "Demo - Filtros y Aceites",
            "Demo - Electricidad Vehicular",
            "Demo - Llantas del Oeste",
            "Demo - Taller y Suministros",
            "Demo - Importadora de Repuestos"
        ];

        return Enumerable.Range(0, nombres.Length)
            .Select(i => new Proveedor
            {
                Nombre = nombres[i],
                Contacto = $"2222-{1000 + i}",
                Direccion = "Alajuela, Costa Rica",
                CondicionesGenerales = i % 2 == 0
                    ? "Entrega por pedido"
                    : "Entrega segun inventario",
                Activo = true
            }).ToList();
    }

    public static List<Repuesto> Repuestos() =>
    [
        new() { Codigo = "FV-REP-001", Nombre = "Filtro de aceite", UnidadMedida = "Unidad", StockActual = 3, StockMinimo = 5 },
        new() { Codigo = "FV-REP-002", Nombre = "Filtro de aire", UnidadMedida = "Unidad", StockActual = 25, StockMinimo = 8 },
        new() { Codigo = "FV-REP-003", Nombre = "Pastillas de freno", UnidadMedida = "Juego", StockActual = 12, StockMinimo = 6 },
        new() { Codigo = "FV-REP-004", Nombre = "Aceite de motor", UnidadMedida = "Litro", StockActual = 4, StockMinimo = 10 },
        new() { Codigo = "FV-REP-005", Nombre = "Bateria 12V", UnidadMedida = "Unidad", StockActual = 15, StockMinimo = 4 },
        new() { Codigo = "FV-REP-006", Nombre = "Correa de distribucion", UnidadMedida = "Unidad", StockActual = 12, StockMinimo = 5 },
        new() { Codigo = "FV-REP-007", Nombre = "Amortiguador", UnidadMedida = "Unidad", StockActual = 2, StockMinimo = 5 },
        new() { Codigo = "FV-REP-008", Nombre = "Bujia", UnidadMedida = "Unidad", StockActual = 40, StockMinimo = 12 },
        new() { Codigo = "FV-REP-009", Nombre = "Disco de freno", UnidadMedida = "Unidad", StockActual = 18, StockMinimo = 6 },
        new() { Codigo = "FV-REP-010", Nombre = "Liquido refrigerante", UnidadMedida = "Litro", StockActual = 3, StockMinimo = 10 }
    ];

    // Recibe los IDs reales de las categorias.
    public static List<Vehiculo> Vehiculos(
        Dictionary<string, int> idsCategoria)
    {
        string[] marcas =
        [
            "Hino", "Mercedes-Benz", "Hyundai", "Toyota",
            "Isuzu", "Nissan", "Ford", "Mitsubishi",
            "Honda", "Chevrolet"
        ];

        string[] modelos =
        [
            "500", "OF 1721", "County", "Hilux", "NPR",
            "NV350", "Transit", "L200", "CB190R", "D-Max"
        ];

        string[] nombres =
        [
            "Camion de carga", "Bus de personal", "Microbus",
            "Pickup de trabajo", "Furgon", "Panel de reparto",
            "Vehiculo administrativo", "Camioneta",
            "Moto de mensajeria", "Unidad de servicio"
        ];

        var categorias = Categorias();

        return Enumerable.Range(0, categorias.Count)
            .Select(i => new Vehiculo
            {
                IdCategoria = idsCategoria[categorias[i].Nombre],
                Codigo = $"FV-DEMO-{i + 1:000}",
                Nombre = nombres[i],
                Placa = $"DM-{i + 1:0000}",
                Marca = marcas[i],
                Modelo = modelos[i],
                Anio = 2017 + (i % 8),
                KilometrajeActual = 18000 + (i * 7000),
                UltimoKilometrajeMantenimiento = 12000 + (i * 7000),
                Criticidad = i % 3 == 0 ? "Alta" : "Media",
                Estado = "Operativo",
                Descripcion = "Activo de prueba para la flota vehicular",
                FechaAdquisicion = new DateTime(2025, 1, 15),
                ValorReferencia = 8500000m + (i * 900000m),
                Activo = true
            }).ToList();
    }


    public static List<OrdenMantenimiento> Ordenes(
        Dictionary<string, int> idsVehiculo)
    {
        string[] motivos =
        [
            "Revision general",
            "Ruido en los frenos",
            "Cambio de aceite",
            "Inspeccion del motor",
            "Revision de luces",
            "Vibracion al conducir",
            "Inspeccion de suspension",
            "Revision del sistema electrico",
            "Revision de llantas",
            "Mantenimiento programado"
        ];

        return Enumerable.Range(0, 10)
            .Select(i => new OrdenMantenimiento
            {
                NumeroOrden = $"DEMO-OM-{i + 1:000}",
                IdVehiculo = idsVehiculo[$"FV-DEMO-{i + 1:000}"],
                TipoMantenimiento = i % 2 == 0
                    ? "Preventivo"
                    : "Correctivo",
                FechaSolicitud = new DateTime(2026, 10, 1)
                    .AddDays(i),
                Prioridad = i % 3 == 0 ? "Alta" : "Media",
                Motivo = motivos[i],
                EstadoActual = "Solicitada",
                CostoTotal = 0m
            }).ToList();
    }
}
