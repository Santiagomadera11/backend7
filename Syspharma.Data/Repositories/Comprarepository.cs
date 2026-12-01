using Microsoft.EntityFrameworkCore;
using Syspharma.Data.Context;
using Syspharma.Data.Entities;
using Syspharma.Domain;
using Syspharma.Domain.DTOs;

namespace Syspharma.Data.Repositories
{
    public interface ICompraRepository
    {
        Task<List<CompraDto>> ObtenerTodos();
        Task<CompraDto?> ObtenerPorId(int id);
        Task<CompraDto> Crear(CompraCreateDto dto);
        Task<CompraDto> Actualizar(CompraUpdateDto dto);
        Task<bool> CambiarEstado(int id, int estadoId);
        Task<CompraDto> ActualizarFactura(int id, CompraFacturaDto dto);
        Task<bool> Eliminar(int id);
        Task<List<object>> ObtenerEstados();
    }

    public class CompraRepository : ICompraRepository
    {
        private readonly SyspharmaContext _context;
        public CompraRepository(SyspharmaContext context) => _context = context;

        private static CompraDto MapDto(Compra c) => new CompraDto
        {
            Id = c.Id,
            NumeroCompra = c.NumeroCompra,
            ProveedorId = c.ProveedorId,
            ProveedorNombre = c.Proveedor?.Nombre ?? "",
            ProveedorDocumento = c.Proveedor?.Documento ?? "",
            UsuarioId = c.UsuarioId,
            UsuarioNombre = c.Usuario?.Nombre ?? "",
            EstadoId = c.EstadoId,
            EstadoNombre = c.Estado?.Nombre ?? "",
            Subtotal = c.Subtotal,
            Iva = c.Iva,
            PorcentajeIva = CalcularPorcentajeIva(c),
            Total = c.Total,
            Notas = c.Notas,
            Observaciones = c.Observaciones,
            FechaCompra = c.FechaCompra,
            FechaEntrega = c.FechaEntrega,
            NumeroFactura = c.NumeroFactura,
            FechaVencimientoFactura = c.FechaVencimientoFactura,
            FechaPago = c.FechaPago,
            Detalles = c.CompraDetalles.Select(d => new CompraDetalleDto
            {
                Id = d.Id,
                ProductoId = d.ProductoId,
                ProductoNombre = d.Producto?.Nombre ?? "",
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                Subtotal = d.Subtotal,
                Lote = d.Lote,
                FechaVencimiento = d.FechaVencimiento,
                PorcentajeGanancia = d.PorcentajeGanancia,
                PrecioVenta = d.PrecioVenta
            }).ToList()
        };

        private static string? LimpiarTexto(string? texto) =>
            string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

        private static decimal CalcularPorcentajeIva(Compra c) =>
            c.Subtotal > 0 ? Math.Round(c.Iva / c.Subtotal * 100, 2) : 0;

        private string GenerarNumeroCompra() =>
            $"COM-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";

        public async Task<List<CompraDto>> ObtenerTodos()
        {
            var compras = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Usuario)
                .Include(c => c.Estado)
                .Include(c => c.CompraDetalles).ThenInclude(d => d.Producto)
                .OrderByDescending(c => c.FechaCompra)
                .ToListAsync();
            return compras.Select(MapDto).ToList();
        }

        public async Task<CompraDto?> ObtenerPorId(int id)
        {
            var c = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Usuario)
                .Include(c => c.Estado)
                .Include(c => c.CompraDetalles).ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(c => c.Id == id);
            return c == null ? null : MapDto(c);
        }

        public async Task<CompraDto> Crear(CompraCreateDto dto)
        {
            var estado = await _context.EstadosCompras
                .FirstOrDefaultAsync(e => e.Nombre.ToLower() == "pendiente")
                ?? throw new Exception("Estado 'pendiente' no encontrado");

            if (dto.Detalles == null || !dto.Detalles.Any())
                throw new Exception("La compra debe contener al menos un producto.");

            foreach (var det in dto.Detalles)
            {
                if (det.Cantidad <= 0)
                    throw new Exception("La cantidad a comprar debe ser mayor a cero.");
                if (det.PrecioUnitario < 0)
                    throw new Exception("El precio unitario (costo) de compra no puede ser negativo.");

                var prod = await _context.Productos
                    .Include(p => p.ProductoMedicamento)
                    .FirstOrDefaultAsync(p => p.Id == det.ProductoId);

                if (prod != null && prod.ProductoMedicamento != null)
                {
                    if (string.IsNullOrWhiteSpace(det.Lote))
                        throw new Exception($"El lote es obligatorio para el medicamento '{prod.Nombre}'.");
                    if (!det.FechaVencimiento.HasValue)
                        throw new Exception($"La fecha de vencimiento es obligatoria para el medicamento '{prod.Nombre}'.");
                    if (det.FechaVencimiento.Value <= DateOnly.FromDateTime(DateTime.Today))
                        throw new Exception($"La fecha de vencimiento para '{prod.Nombre}' debe ser una fecha futura.");
                }
            }

            var subtotal = dto.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            var porcentajeIva = dto.PorcentajeIva ?? 0;
            var iva = Math.Round(subtotal * porcentajeIva / 100, 2);
            var total = subtotal + iva;

            var compra = new Compra
            {
                NumeroCompra = GenerarNumeroCompra(),
                ProveedorId = dto.ProveedorId,
                UsuarioId = dto.UsuarioId,
                EstadoId = estado.Id,
                Subtotal = subtotal,
                Iva = iva,
                Total = total,
                Notas = dto.Notas,
                Observaciones = dto.Observaciones,
                FechaCompra = DateTime.Now,
                FechaEntrega = dto.FechaEntrega,
                NumeroFactura = LimpiarTexto(dto.NumeroFactura),
                FechaVencimientoFactura = dto.FechaVencimientoFactura,
                FechaPago = dto.FechaPago,
                CompraDetalles = dto.Detalles.Select(d => new CompraDetalle
                {
                    ProductoId = d.ProductoId,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Subtotal = Math.Round(d.Cantidad * d.PrecioUnitario, 2),
                    Lote = d.Lote,
                    FechaVencimiento = d.FechaVencimiento,
                    PorcentajeGanancia = d.PorcentajeGanancia,
                    PrecioVenta = PrecioVentaCalculator.Calcular(d.PrecioUnitario, d.PorcentajeGanancia)
                }).ToList()
            };

            _context.Compras.Add(compra);
            await _context.SaveChangesAsync();

            compra.NumeroCompra = $"COM-{compra.Id:D5}";
            await _context.SaveChangesAsync();

            return await ObtenerPorId(compra.Id) ?? MapDto(compra);
        }

        public async Task<CompraDto> Actualizar(CompraUpdateDto dto)
        {
            var compra = await _context.Compras
                .Include(c => c.CompraDetalles)
                .FirstOrDefaultAsync(c => c.Id == dto.Id)
                ?? throw new Exception("Compra no encontrada");

            var estadoRecibida = await _context.EstadosCompras.FirstOrDefaultAsync(e => e.Nombre.ToLower() == "recibida");
            if (estadoRecibida != null)
            {
                if (compra.EstadoId == estadoRecibida.Id)
                    throw new Exception("No se puede editar una compra ya recibida: ya generó stock y lotes reales. Si necesitas corregirla, primero cámbiala a otro estado (esto revierte el stock/lotes, o se bloqueará si ya se vendió algo), corrígela, y vuelve a marcarla como recibida.");
                if (dto.EstadoId == estadoRecibida.Id)
                    throw new Exception("Para marcar una compra como recibida usa el botón de cambiar estado, no la edición: solo ese flujo genera los lotes y el stock correspondiente.");
            }

            foreach (var det in dto.Detalles)
            {
                var prod = await _context.Productos
                    .Include(p => p.ProductoMedicamento)
                    .FirstOrDefaultAsync(p => p.Id == det.ProductoId);

                if (prod != null && prod.ProductoMedicamento != null)
                {
                    if (string.IsNullOrWhiteSpace(det.Lote))
                        throw new Exception($"El lote es obligatorio para el medicamento '{prod.Nombre}'.");
                    if (!det.FechaVencimiento.HasValue)
                        throw new Exception($"La fecha de vencimiento es obligatoria para el medicamento '{prod.Nombre}'.");
                    if (det.FechaVencimiento.Value <= DateOnly.FromDateTime(DateTime.Today))
                        throw new Exception($"La fecha de vencimiento para '{prod.Nombre}' debe ser una fecha futura.");
                }
            }

            compra.ProveedorId = dto.ProveedorId;
            compra.EstadoId = dto.EstadoId;
            compra.Notas = dto.Notas;
            compra.Observaciones = dto.Observaciones;
            compra.FechaEntrega = dto.FechaEntrega;
            compra.NumeroFactura = LimpiarTexto(dto.NumeroFactura);
            compra.FechaVencimientoFactura = dto.FechaVencimientoFactura;
            compra.FechaPago = dto.FechaPago;

            _context.CompraDetalles.RemoveRange(compra.CompraDetalles);

            var subtotal = dto.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            var porcentajeIva = dto.PorcentajeIva ?? CalcularPorcentajeIva(compra);
            var iva = Math.Round(subtotal * porcentajeIva / 100, 2);

            compra.Subtotal = subtotal;
            compra.Iva = iva;
            compra.Total = subtotal + iva;
            compra.CompraDetalles = dto.Detalles.Select(d => new CompraDetalle
            {
                CompraId = compra.Id,
                ProductoId = d.ProductoId,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                Subtotal = Math.Round(d.Cantidad * d.PrecioUnitario, 2),
                Lote = d.Lote,
                FechaVencimiento = d.FechaVencimiento,
                PorcentajeGanancia = d.PorcentajeGanancia,
                PrecioVenta = PrecioVentaCalculator.Calcular(d.PrecioUnitario, d.PorcentajeGanancia)
            }).ToList();

            await _context.SaveChangesAsync();
            return await ObtenerPorId(compra.Id) ?? MapDto(compra);
        }

        // Si el mismo producto llega en varios lotes, se usa el precio más alto para no perder margen.
        private async Task AplicarPreciosVenta(IEnumerable<CompraDetalle> detalles)
        {
            var precios = detalles
                .Where(d => d.PrecioVenta.HasValue)
                .GroupBy(d => d.ProductoId)
                .ToDictionary(g => g.Key, g => g.Max(d => d.PrecioVenta!.Value));

            foreach (var (productoId, precioNuevo) in precios)
            {
                var producto = await _context.Productos
                    .Include(p => p.FormasVenta)
                    .FirstOrDefaultAsync(p => p.Id == productoId);
                if (producto == null || producto.Precio == precioNuevo) continue;

                foreach (var forma in producto.FormasVenta)
                {
                    forma.Precio = forma.Tipo == "Unidad"
                        ? precioNuevo
                        : PrecioVentaCalculator.AjustarFormaVenta(forma.Precio, forma.FactorUnidades, producto.Precio, precioNuevo);
                }

                producto.Precio = precioNuevo;
                producto.UltimaActualizacion = DateTime.Now;
            }
        }

        public async Task<bool> CambiarEstado(int id, int estadoId)
        {
            var c = await _context.Compras
                .Include(x => x.CompraDetalles)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (c == null) return false;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {

            var estadoRecibida = await _context.EstadosCompras.FirstOrDefaultAsync(e => e.Nombre.ToLower() == "recibida");
            var eraRecibida = estadoRecibida != null && c.EstadoId == estadoRecibida.Id;
            var seraRecibida = estadoRecibida != null && estadoId == estadoRecibida.Id;

            if (eraRecibida && !seraRecibida)
            {
                var lotes = await _context.Lotes.Where(l => l.CompraId == id).ToListAsync();
                if (lotes.Any())
                {
                    var loteIds = lotes.Select(l => l.Id).ToList();
                    var yaVendido = await _context.VentaDetalleLotes.AnyAsync(vdl => loteIds.Contains(vdl.LoteId));
                    if (yaVendido)
                        throw new Exception("No se puede cambiar el estado: ya se vendieron unidades de los lotes generados por esta compra. Anula esas ventas primero si necesitas revertir la recepción.");

                    foreach (var lote in lotes)
                    {
                        var prod = await _context.Productos.FindAsync(lote.ProductoId);
                        if (prod != null) prod.Stock -= lote.Cantidad;
                    }
                    _context.Lotes.RemoveRange(lotes);
                }
            }

            c.EstadoId = estadoId;

            if (seraRecibida && !eraRecibida)
            {
                if (!await _context.Lotes.AnyAsync(l => l.CompraId == id))
                {
                    foreach (var det in c.CompraDetalles)
                    {
                        var lote = new Lote
                        {
                            ProductoId = det.ProductoId,
                            CompraId = c.Id,
                            NumeroLote = det.Lote ?? $"LOTE-{c.NumeroCompra}-{det.ProductoId}",
                            Cantidad = det.Cantidad,
                            FechaVencimiento = det.FechaVencimiento ?? DateOnly.FromDateTime(DateTime.Today.AddYears(1)),
                            CostoUnitario = det.PrecioUnitario,
                            PorcentajeGanancia = det.PorcentajeGanancia,
                            PrecioVenta = det.PrecioVenta,
                            FechaCreacion = DateTime.Now
                        };
                        _context.Lotes.Add(lote);

                        var prod = await _context.Productos.FindAsync(det.ProductoId);
                        if (prod != null)
                        {
                            prod.Stock += det.Cantidad;
                        }
                    }

                    await AplicarPreciosVenta(c.CompraDetalles);
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Solo cambia los datos de la factura; por eso se permite también en compras recibidas.
        public async Task<CompraDto> ActualizarFactura(int id, CompraFacturaDto dto)
        {
            var compra = await _context.Compras
                .Include(c => c.Estado)
                .FirstOrDefaultAsync(c => c.Id == id)
                ?? throw new Exception("Compra no encontrada");

            if (compra.Estado.Nombre.ToLower() == "cancelada")
                throw new Exception("No se puede modificar la factura de una compra cancelada.");
            if (!dto.FechaPago.HasValue && !dto.FechaVencimientoFactura.HasValue)
                throw new Exception("Indica la fecha de vencimiento o marca la factura como pagada.");

            compra.NumeroFactura = LimpiarTexto(dto.NumeroFactura);
            compra.FechaVencimientoFactura = dto.FechaVencimientoFactura;
            compra.FechaPago = dto.FechaPago;
            await _context.SaveChangesAsync();

            return await ObtenerPorId(id) ?? MapDto(compra);
        }

        public async Task<bool> Eliminar(int id)
        {
            var compra = await _context.Compras
                .Include(c => c.CompraDetalles)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (compra == null) return false;

            var tieneLotes = await _context.Lotes.AnyAsync(l => l.CompraId == id);
            if (tieneLotes)
                throw new Exception("No se puede eliminar una compra que ya generó lotes de inventario. Cambia su estado fuera de 'Recibida' primero (revierte el stock/lotes) y luego elimínala.");

            _context.CompraDetalles.RemoveRange(compra.CompraDetalles);
            _context.Compras.Remove(compra);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<object>> ObtenerEstados() =>
            await _context.EstadosCompras.Select(e => (object)new { e.Id, e.Nombre }).ToListAsync();
    }
}
