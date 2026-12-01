using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Syspharma.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarEgresosConsultorio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "egresos_consultorio",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    concepto = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    categoria = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    monto = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    medicoId = table.Column<int>(type: "integer", nullable: true),
                    observaciones = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    usuarioId = table.Column<int>(type: "integer", nullable: false),
                    fechaCreacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "timezone('America/Bogota', now())"),
                    anulado = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    fechaAnulacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    motivoAnulacion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    usuarioAnulacionId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_egresos_consultorio", x => x.id);
                    table.ForeignKey(
                        name: "FK_EgresosConsultorio_Medicos",
                        column: x => x.medicoId,
                        principalTable: "medicos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_EgresosConsultorio_Usuarios",
                        column: x => x.usuarioId,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EgresosConsultorio_UsuariosAnulacion",
                        column: x => x.usuarioAnulacionId,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_egresos_consultorio_fecha",
                table: "egresos_consultorio",
                column: "fecha");

            migrationBuilder.CreateIndex(
                name: "IX_egresos_consultorio_medicoId",
                table: "egresos_consultorio",
                column: "medicoId");

            migrationBuilder.CreateIndex(
                name: "IX_egresos_consultorio_usuarioAnulacionId",
                table: "egresos_consultorio",
                column: "usuarioAnulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_egresos_consultorio_usuarioId",
                table: "egresos_consultorio",
                column: "usuarioId");

            // En Supabase evita que la tabla quede expuesta por la API pública; el backend entra como dueño.
            migrationBuilder.Sql("ALTER TABLE egresos_consultorio ENABLE ROW LEVEL SECURITY;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "egresos_consultorio");
        }
    }
}
