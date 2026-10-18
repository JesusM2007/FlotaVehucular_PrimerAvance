using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlotaVehicular.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GenerarIdsCategorias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "CategoriaActivoIds");

            // Continúa después de los IDs existentes sin recrear tablas ni relaciones.
            migrationBuilder.Sql("""
                DECLARE @siguiente bigint;
                SELECT @siguiente = COALESCE(MAX(CAST([IdCategoria] AS bigint)), 0) + 1
                FROM [CategoriaActivo] WITH (TABLOCKX, HOLDLOCK);
                IF @siguiente < 1 SET @siguiente = 1;
                IF @siguiente > 2147483647
                    THROW 50001, 'No quedan identificadores disponibles para categorías.', 1;
                DECLARE @sql nvarchar(200) = N'ALTER SEQUENCE [CategoriaActivoIds] RESTART WITH '
                    + CONVERT(nvarchar(20), @siguiente);
                EXEC sp_executesql @sql;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "IdCategoria",
                table: "CategoriaActivo",
                type: "int",
                nullable: false,
                defaultValueSql: "NEXT VALUE FOR [CategoriaActivoIds]",
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "IdCategoria",
                table: "CategoriaActivo",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValueSql: "NEXT VALUE FOR [CategoriaActivoIds]");

            migrationBuilder.DropSequence(
                name: "CategoriaActivoIds");
        }
    }
}
