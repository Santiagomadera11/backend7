using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Syspharma.Data.Migrations
{
    /// <inheritdoc />
    public partial class RedondearPreciosCentena : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Precios de venta a la centena más cercana (12.550 → 12.600, 12.540 → 12.500); un precio mayor que cero no baja de $100.
            migrationBuilder.Sql(@"UPDATE productos SET precio = GREATEST(ROUND(precio / 100) * 100, 100) WHERE precio > 0;");
            // El blíster y la caja valen sus unidades por el precio de la unidad.
            migrationBuilder.Sql(@"UPDATE producto_forma_venta f SET precio = p.precio * f.""factorUnidades"" FROM productos p WHERE p.id = f.""productoId"";");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
