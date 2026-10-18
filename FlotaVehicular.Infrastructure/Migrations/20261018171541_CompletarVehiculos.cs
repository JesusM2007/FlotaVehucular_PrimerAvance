using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlotaVehicular.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CompletarVehiculos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "VehiculoIds");

            migrationBuilder.Sql("""
                DECLARE @siguiente bigint;
                SELECT @siguiente = COALESCE(MAX(CAST([IdVehiculo] AS bigint)), 0) + 1
                FROM [Vehiculo] WITH (TABLOCKX, HOLDLOCK);
                IF @siguiente < 1 SET @siguiente = 1;
                IF @siguiente > 2147483647
                    THROW 50001, 'No quedan identificadores disponibles para vehículos.', 1;
                DECLARE @sql nvarchar(200) = N'ALTER SEQUENCE [VehiculoIds] RESTART WITH '
                    + CONVERT(nvarchar(20), @siguiente);
                EXEC sp_executesql @sql;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "IdVehiculo",
                table: "Vehiculo",
                type: "int",
                nullable: false,
                defaultValueSql: "NEXT VALUE FOR [VehiculoIds]",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Nombre",
                table: "Vehiculo",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE [Vehiculo]
                SET [Nombre] = CONCAT([Marca], N' ', [Modelo], N' (', [Placa], N')');
                """);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Vehiculo",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nombre",
                table: "Vehiculo");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Vehiculo");

            migrationBuilder.AlterColumn<int>(
                name: "IdVehiculo",
                table: "Vehiculo",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValueSql: "NEXT VALUE FOR [VehiculoIds]");

            migrationBuilder.DropSequence(
                name: "VehiculoIds");
        }
    }
}
