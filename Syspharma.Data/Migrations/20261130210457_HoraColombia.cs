using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Syspharma.Data.Migrations
{
    /// <inheritdoc />
    public partial class HoraColombia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaVenta",
                table: "ventas",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "usuarios",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaApertura",
                table: "turnos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "tipos_documento",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "servicios",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaAsignacion",
                table: "roles_permisos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "roles",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "proveedores",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ultimaActualizacion",
                table: "productos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "productos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "presentaciones",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "metodos_pago",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "medicos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "marcas",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "lotes",
                type: "timestamp",
                nullable: false,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaGasto",
                table: "gastos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaDevolucion",
                table: "Devoluciones",
                type: "timestamp",
                nullable: false,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaActualizacion",
                table: "configuracion",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCompra",
                table: "compras",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "citas",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "categorias",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "categoria_servicios",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "timezone('America/Bogota', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "now()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaVenta",
                table: "ventas",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "usuarios",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaApertura",
                table: "turnos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "tipos_documento",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "servicios",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaAsignacion",
                table: "roles_permisos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "roles",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "proveedores",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ultimaActualizacion",
                table: "productos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "productos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "presentaciones",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "metodos_pago",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "medicos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "marcas",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "lotes",
                type: "timestamp",
                nullable: false,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaGasto",
                table: "gastos",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaDevolucion",
                table: "Devoluciones",
                type: "timestamp",
                nullable: false,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaActualizacion",
                table: "configuracion",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCompra",
                table: "compras",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "citas",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "categorias",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaCreacion",
                table: "categoria_servicios",
                type: "timestamp",
                nullable: true,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp",
                oldNullable: true,
                oldDefaultValueSql: "timezone('America/Bogota', now())");
        }
    }
}
