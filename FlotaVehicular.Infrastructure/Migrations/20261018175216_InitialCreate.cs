using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlotaVehicular.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "CategoriaActivoIds");

            migrationBuilder.CreateSequence<int>(
                name: "VehiculoIds");

            migrationBuilder.CreateTable(
                name: "CategoriaActivo",
                columns: table => new
                {
                    IdCategoria = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [CategoriaActivoIds]"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IntervaloKm = table.Column<int>(type: "int", nullable: false),
                    IntervaloDias = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriaActivo", x => x.IdCategoria);
                });

            migrationBuilder.CreateTable(
                name: "Especialidad",
                columns: table => new
                {
                    IdEspecialidad = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidad", x => x.IdEspecialidad);
                });

            migrationBuilder.CreateTable(
                name: "Proveedor",
                columns: table => new
                {
                    IdProveedor = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Contacto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CondicionesGenerales = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proveedor", x => x.IdProveedor);
                });

            migrationBuilder.CreateTable(
                name: "Repuesto",
                columns: table => new
                {
                    IdRepuesto = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UnidadMedida = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StockActual = table.Column<int>(type: "int", nullable: false),
                    StockMinimo = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Repuesto", x => x.IdRepuesto);
                });

            migrationBuilder.CreateTable(
                name: "Tecnico",
                columns: table => new
                {
                    IdTecnico = table.Column<int>(type: "int", nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Identificacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Contacto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Disponibilidad = table.Column<bool>(type: "bit", nullable: false),
                    TarifaPorHora = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tecnico", x => x.IdTecnico);
                });

            migrationBuilder.CreateTable(
                name: "Vehiculo",
                columns: table => new
                {
                    IdVehiculo = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [VehiculoIds]"),
                    IdCategoria = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Placa = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Marca = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Modelo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Anio = table.Column<int>(type: "int", nullable: false),
                    KilometrajeActual = table.Column<int>(type: "int", nullable: false),
                    UltimoKilometrajeMantenimiento = table.Column<int>(type: "int", nullable: false),
                    Criticidad = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FechaAdquisicion = table.Column<DateTime>(type: "date", nullable: false),
                    ValorReferencia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Imagen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehiculo", x => x.IdVehiculo);
                    table.ForeignKey(
                        name: "FK_Vehiculo_CategoriaActivo_IdCategoria",
                        column: x => x.IdCategoria,
                        principalTable: "CategoriaActivo",
                        principalColumn: "IdCategoria",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RepuestoProveedor",
                columns: table => new
                {
                    IdRepuesto = table.Column<int>(type: "int", nullable: false),
                    IdProveedor = table.Column<int>(type: "int", nullable: false),
                    PrecioOfrecido = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TiempoEntregaDias = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepuestoProveedor", x => new { x.IdRepuesto, x.IdProveedor });
                    table.ForeignKey(
                        name: "FK_RepuestoProveedor_Proveedor_IdProveedor",
                        column: x => x.IdProveedor,
                        principalTable: "Proveedor",
                        principalColumn: "IdProveedor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepuestoProveedor_Repuesto_IdRepuesto",
                        column: x => x.IdRepuesto,
                        principalTable: "Repuesto",
                        principalColumn: "IdRepuesto",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TecnicoEspecialidad",
                columns: table => new
                {
                    IdTecnico = table.Column<int>(type: "int", nullable: false),
                    IdEspecialidad = table.Column<int>(type: "int", nullable: false),
                    NivelCertificacion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaDesde = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TecnicoEspecialidad", x => new { x.IdTecnico, x.IdEspecialidad });
                    table.ForeignKey(
                        name: "FK_TecnicoEspecialidad_Especialidad_IdEspecialidad",
                        column: x => x.IdEspecialidad,
                        principalTable: "Especialidad",
                        principalColumn: "IdEspecialidad",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TecnicoEspecialidad_Tecnico_IdTecnico",
                        column: x => x.IdTecnico,
                        principalTable: "Tecnico",
                        principalColumn: "IdTecnico",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistorialEstadoActivo",
                columns: table => new
                {
                    IdHistorial = table.Column<int>(type: "int", nullable: false),
                    IdVehiculo = table.Column<int>(type: "int", nullable: false),
                    EstadoAnterior = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EstadoNuevo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    UsuarioResponsable = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialEstadoActivo", x => x.IdHistorial);
                    table.ForeignKey(
                        name: "FK_HistorialEstadoActivo_Vehiculo_IdVehiculo",
                        column: x => x.IdVehiculo,
                        principalTable: "Vehiculo",
                        principalColumn: "IdVehiculo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenMantenimiento",
                columns: table => new
                {
                    IdOrden = table.Column<int>(type: "int", nullable: false),
                    NumeroOrden = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdVehiculo = table.Column<int>(type: "int", nullable: false),
                    TipoMantenimiento = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaSolicitud = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    FechaProgramada = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaCierre = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Prioridad = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CostoTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EstadoActual = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenMantenimiento", x => x.IdOrden);
                    table.ForeignKey(
                        name: "FK_OrdenMantenimiento_Vehiculo_IdVehiculo",
                        column: x => x.IdVehiculo,
                        principalTable: "Vehiculo",
                        principalColumn: "IdVehiculo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AsignacionTecnico",
                columns: table => new
                {
                    IdAsignacion = table.Column<int>(type: "int", nullable: false),
                    IdOrden = table.Column<int>(type: "int", nullable: false),
                    IdTecnico = table.Column<int>(type: "int", nullable: false),
                    HorasTrabajadas = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionTecnico", x => x.IdAsignacion);
                    table.ForeignKey(
                        name: "FK_AsignacionTecnico_OrdenMantenimiento_IdOrden",
                        column: x => x.IdOrden,
                        principalTable: "OrdenMantenimiento",
                        principalColumn: "IdOrden",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AsignacionTecnico_Tecnico_IdTecnico",
                        column: x => x.IdTecnico,
                        principalTable: "Tecnico",
                        principalColumn: "IdTecnico",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetalleRepuesto",
                columns: table => new
                {
                    IdOrden = table.Column<int>(type: "int", nullable: false),
                    IdRepuesto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleRepuesto", x => new { x.IdOrden, x.IdRepuesto });
                    table.ForeignKey(
                        name: "FK_DetalleRepuesto_OrdenMantenimiento_IdOrden",
                        column: x => x.IdOrden,
                        principalTable: "OrdenMantenimiento",
                        principalColumn: "IdOrden",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetalleRepuesto_Repuesto_IdRepuesto",
                        column: x => x.IdRepuesto,
                        principalTable: "Repuesto",
                        principalColumn: "IdRepuesto",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistorialEstadoOrden",
                columns: table => new
                {
                    IdHistorial = table.Column<int>(type: "int", nullable: false),
                    IdOrden = table.Column<int>(type: "int", nullable: false),
                    EstadoAnterior = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EstadoNuevo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    UsuarioResponsable = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialEstadoOrden", x => x.IdHistorial);
                    table.ForeignKey(
                        name: "FK_HistorialEstadoOrden_OrdenMantenimiento_IdOrden",
                        column: x => x.IdOrden,
                        principalTable: "OrdenMantenimiento",
                        principalColumn: "IdOrden",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionTecnico_IdOrden",
                table: "AsignacionTecnico",
                column: "IdOrden");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionTecnico_IdTecnico",
                table: "AsignacionTecnico",
                column: "IdTecnico");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaActivo_Nombre",
                table: "CategoriaActivo",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DetalleRepuesto_IdRepuesto",
                table: "DetalleRepuesto",
                column: "IdRepuesto");

            migrationBuilder.CreateIndex(
                name: "IX_Especialidad_Nombre",
                table: "Especialidad",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoActivo_IdVehiculo",
                table: "HistorialEstadoActivo",
                column: "IdVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoOrden_IdOrden",
                table: "HistorialEstadoOrden",
                column: "IdOrden");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenMantenimiento_IdVehiculo",
                table: "OrdenMantenimiento",
                column: "IdVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenMantenimiento_NumeroOrden",
                table: "OrdenMantenimiento",
                column: "NumeroOrden",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Repuesto_Codigo",
                table: "Repuesto",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RepuestoProveedor_IdProveedor",
                table: "RepuestoProveedor",
                column: "IdProveedor");

            migrationBuilder.CreateIndex(
                name: "IX_Tecnico_Identificacion",
                table: "Tecnico",
                column: "Identificacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TecnicoEspecialidad_IdEspecialidad",
                table: "TecnicoEspecialidad",
                column: "IdEspecialidad");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculo_Codigo",
                table: "Vehiculo",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculo_IdCategoria",
                table: "Vehiculo",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculo_Placa",
                table: "Vehiculo",
                column: "Placa",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsignacionTecnico");

            migrationBuilder.DropTable(
                name: "DetalleRepuesto");

            migrationBuilder.DropTable(
                name: "HistorialEstadoActivo");

            migrationBuilder.DropTable(
                name: "HistorialEstadoOrden");

            migrationBuilder.DropTable(
                name: "RepuestoProveedor");

            migrationBuilder.DropTable(
                name: "TecnicoEspecialidad");

            migrationBuilder.DropTable(
                name: "OrdenMantenimiento");

            migrationBuilder.DropTable(
                name: "Proveedor");

            migrationBuilder.DropTable(
                name: "Repuesto");

            migrationBuilder.DropTable(
                name: "Especialidad");

            migrationBuilder.DropTable(
                name: "Tecnico");

            migrationBuilder.DropTable(
                name: "Vehiculo");

            migrationBuilder.DropTable(
                name: "CategoriaActivo");

            migrationBuilder.DropSequence(
                name: "CategoriaActivoIds");

            migrationBuilder.DropSequence(
                name: "VehiculoIds");
        }
    }
}
