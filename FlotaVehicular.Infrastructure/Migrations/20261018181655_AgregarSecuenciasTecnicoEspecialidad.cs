using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlotaVehicular.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarSecuenciasTecnicoEspecialidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "EspecialidadIds");

            migrationBuilder.CreateSequence<int>(
                name: "TecnicoIds");

            // Continúa después de los IDs existentes sin recrear tablas ni relaciones.
            migrationBuilder.Sql("""
                DECLARE @siguiente bigint;
                SELECT @siguiente = COALESCE(MAX(CAST([IdTecnico] AS bigint)), 0) + 1
                FROM [Tecnico] WITH (TABLOCKX, HOLDLOCK);
                IF @siguiente < 1 SET @siguiente = 1;
                IF @siguiente > 2147483647
                    THROW 50001, 'No quedan identificadores disponibles para técnicos.', 1;
                DECLARE @sql nvarchar(200) = N'ALTER SEQUENCE [TecnicoIds] RESTART WITH '
                    + CONVERT(nvarchar(20), @siguiente);
                EXEC sp_executesql @sql;
                """);

            migrationBuilder.Sql("""
                DECLARE @siguiente bigint;
                SELECT @siguiente = COALESCE(MAX(CAST([IdEspecialidad] AS bigint)), 0) + 1
                FROM [Especialidad] WITH (TABLOCKX, HOLDLOCK);
                IF @siguiente < 1 SET @siguiente = 1;
                IF @siguiente > 2147483647
                    THROW 50001, 'No quedan identificadores disponibles para especialidades.', 1;
                DECLARE @sql nvarchar(200) = N'ALTER SEQUENCE [EspecialidadIds] RESTART WITH '
                    + CONVERT(nvarchar(20), @siguiente);
                EXEC sp_executesql @sql;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "IdTecnico",
                table: "Tecnico",
                type: "int",
                nullable: false,
                defaultValueSql: "NEXT VALUE FOR [TecnicoIds]",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "IdEspecialidad",
                table: "Especialidad",
                type: "int",
                nullable: false,
                defaultValueSql: "NEXT VALUE FOR [EspecialidadIds]",
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Primero se quita el DEFAULT que referencia cada secuencia; las
            // secuencias no pueden eliminarse mientras estén en uso.
            migrationBuilder.AlterColumn<int>(
                name: "IdEspecialidad",
                table: "Especialidad",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValueSql: "NEXT VALUE FOR [EspecialidadIds]");

            migrationBuilder.AlterColumn<int>(
                name: "IdTecnico",
                table: "Tecnico",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValueSql: "NEXT VALUE FOR [TecnicoIds]");

            migrationBuilder.DropSequence(
                name: "EspecialidadIds");

            migrationBuilder.DropSequence(
                name: "TecnicoIds");
        }
    }
}
