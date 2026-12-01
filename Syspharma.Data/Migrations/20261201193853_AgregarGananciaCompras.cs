using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Syspharma.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarGananciaCompras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "porcentajeGanancia",
                table: "lotes",
                type: "numeric(5,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "precioVenta",
                table: "lotes",
                type: "numeric(12,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "porcentajeGanancia",
                table: "compra_detalles",
                type: "numeric(5,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "precioVenta",
                table: "compra_detalles",
                type: "numeric(12,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "porcentajeGanancia",
                table: "lotes");

            migrationBuilder.DropColumn(
                name: "precioVenta",
                table: "lotes");

            migrationBuilder.DropColumn(
                name: "porcentajeGanancia",
                table: "compra_detalles");

            migrationBuilder.DropColumn(
                name: "precioVenta",
                table: "compra_detalles");
        }
    }
}
