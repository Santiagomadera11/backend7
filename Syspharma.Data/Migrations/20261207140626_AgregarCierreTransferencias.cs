using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Syspharma.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCierreTransferencias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "diferenciaTransferencias",
                table: "turnos",
                type: "numeric(12,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "montoTransferencias",
                table: "turnos",
                type: "numeric(12,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ventasTransferencias",
                table: "turnos",
                type: "numeric(12,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "diferenciaTransferencias",
                table: "turnos");

            migrationBuilder.DropColumn(
                name: "montoTransferencias",
                table: "turnos");

            migrationBuilder.DropColumn(
                name: "ventasTransferencias",
                table: "turnos");
        }
    }
}
