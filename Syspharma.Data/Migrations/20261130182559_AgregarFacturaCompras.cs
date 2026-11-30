using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Syspharma.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarFacturaCompras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "fechaPago",
                table: "compras",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "fechaVencimientoFactura",
                table: "compras",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "numeroFactura",
                table: "compras",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "fechaPago",
                table: "compras");

            migrationBuilder.DropColumn(
                name: "fechaVencimientoFactura",
                table: "compras");

            migrationBuilder.DropColumn(
                name: "numeroFactura",
                table: "compras");
        }
    }
}
