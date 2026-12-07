using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Syspharma.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarViasAdministracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "vias_administracion",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fechaCreacion = table.Column<DateTime>(type: "timestamp", nullable: true, defaultValueSql: "timezone('America/Bogota', now())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vias_administracion", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_vias_administracion_nombre",
                table: "vias_administracion",
                column: "nombre",
                unique: true);

            // Vías iniciales y las que ya tengan los productos guardados.
            migrationBuilder.Sql(@"
                INSERT INTO vias_administracion (nombre)
                SELECT v FROM (VALUES ('Oral'), ('Inyectable'), ('Tópica'), ('Inhalatoria'), ('Sublingual'), ('Rectal'),
                                      ('Oftálmica'), ('Ótica'), ('Nasal'), ('Vaginal'), ('Transdérmica'),
                                      ('Intramuscular'), ('Intravenosa'), ('Subcutánea')) AS d(v)
                UNION
                SELECT DISTINCT trim(""viaAdministracion"") FROM producto_medicamento
                WHERE ""viaAdministracion"" IS NOT NULL AND trim(""viaAdministracion"") <> '' AND length(trim(""viaAdministracion"")) <= 50
                ON CONFLICT DO NOTHING;");

            // En Supabase evita que la tabla quede expuesta por la API pública; el backend entra como dueño.
            migrationBuilder.Sql("ALTER TABLE vias_administracion ENABLE ROW LEVEL SECURITY;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "vias_administracion");
        }
    }
}
