using Microsoft.EntityFrameworkCore;
using Syspharma.Data.Context;
using Syspharma.Data.Entities;
using Syspharma.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Syspharma.Data.Repositories
{
    public interface ITurnoRepository
    {
        Task<List<TurnoDto>> ObtenerTodos();
        Task<TurnoDto?> ObtenerPorId(int id);
        Task<TurnoDto?> ObtenerTurnoActivo(int usuarioId);
        Task<TurnoDto> Abrir(TurnoAbrirDto dto);
        Task<TurnoDto> Cerrar(TurnoCerrarDto dto);
        Task<bool> Eliminar(int id);
    }

    public class TurnoRepository : ITurnoRepository
    {
        private readonly SyspharmaContext _context;
        public TurnoRepository(SyspharmaContext context) => _context = context;

        private const int EstadoVentaAnulada = 3;

        private static bool EsEfectivo(string? metodo) =>
            (metodo ?? "").Contains("efectivo", StringComparison.OrdinalIgnoreCase);

        // Ventas de productos por medio de pago de cada turno (sin anuladas).
        private async Task<Dictionary<int, List<TurnoVentasMetodoDto>>> VentasPorMetodo(List<int> turnoIds)
        {
            var filas = await _context.Ventas
                .Where(v => v.TurnoId.HasValue && turnoIds.Contains(v.TurnoId.Value) && v.EstadoId != EstadoVentaAnulada)
                .Select(v => new
                {
                    TurnoId = v.TurnoId!.Value,
                    Metodo = v.MetodoPago.Nombre,
                    v.PorcentajeIva,
                    Subtotal = v.VentaDetalles.Sum(d => (decimal?)d.Subtotal) ?? 0
                })
                .ToListAsync();

            return filas
                .Where(f => f.Subtotal > 0)
                .GroupBy(f => f.TurnoId)
                .ToDictionary(g => g.Key, g => g
                    .GroupBy(f => f.Metodo ?? "Sin método")
                    .Select(m => new TurnoVentasMetodoDto
                    {
                        Metodo = m.Key,
                        Total = m.Sum(f => f.Subtotal + Math.Round(f.Subtotal * (f.PorcentajeIva / 100m), 2)),
                        Cantidad = m.Count()
                    })
                    .OrderByDescending(m => EsEfectivo(m.Metodo)).ThenByDescending(m => m.Total)
                    .ToList());
        }

        private static TurnoDto MapDto(Turno t, List<TurnoVentasMetodoDto>? metodos = null)
        {
            metodos ??= new List<TurnoVentasMetodoDto>();
            var transferencias = t.VentasTransferencias
                ?? metodos.Where(m => !EsEfectivo(m.Metodo)).Sum(m => m.Total);
            // Las devoluciones y anulaciones ya están descontadas de TotalVentas y se asumen en efectivo.
            var ventasEfectivo = t.TotalVentas - transferencias;
            return new TurnoDto
            {
                Id = t.Id,
                UsuarioId = t.UsuarioId,
                UsuarioNombre = t.Usuario?.Nombre ?? "N/A",
                Estado = t.Estado.Trim(),
                MontoBase = t.MontoBase,
                MontoFinal = t.MontoFinal,
                TotalVentas = t.TotalVentas,
                TotalGastos = t.TotalGastos,
                ResumenVentas = t.ResumenVentas,
                ResumenServicios = t.ResumenServicios,
                ResumenErroresCaja = t.ResumenErroresCaja,
                Diferencia = t.Diferencia,
                Notas = t.Notas,
                FechaApertura = t.FechaApertura,
                FechaCierre = t.FechaCierre,
                VentasEfectivo = ventasEfectivo,
                VentasTransferencias = transferencias,
                EfectivoEsperado = t.MontoBase + ventasEfectivo - t.TotalGastos,
                MontoTransferencias = t.MontoTransferencias,
                DiferenciaTransferencias = t.DiferenciaTransferencias,
                VentasPorMetodo = metodos
            };
        }

        private async Task<TurnoDto> MapConMetodos(Turno t)
        {
            var metodos = await VentasPorMetodo(new List<int> { t.Id });
            return MapDto(t, metodos.GetValueOrDefault(t.Id));
        }

        public async Task<List<TurnoDto>> ObtenerTodos()
        {
            var turnos = await _context.Turnos.Include(t => t.Usuario).OrderByDescending(t => t.FechaApertura).ToListAsync();
            var metodos = await VentasPorMetodo(turnos.Select(t => t.Id).ToList());
            return turnos.Select(t => MapDto(t, metodos.GetValueOrDefault(t.Id))).ToList();
        }

        public async Task<TurnoDto?> ObtenerPorId(int id)
        {
            var t = await _context.Turnos.Include(t => t.Usuario).FirstOrDefaultAsync(t => t.Id == id);
            return t == null ? null : await MapConMetodos(t);
        }

        public async Task<TurnoDto?> ObtenerTurnoActivo(int usuarioId)
        {
            var turno = await _context.Turnos.Include(t => t.Usuario)
                .Where(t => t.Estado.Contains("activo"))
                .OrderByDescending(t => t.Id)
                .FirstOrDefaultAsync();
            return turno == null ? null : await MapConMetodos(turno);
        }

        public async Task<TurnoDto> Abrir(TurnoAbrirDto dto)
        {
            var existe = await _context.Turnos.AnyAsync(t => t.Estado.Contains("activo"));
            if (existe) throw new Exception("Ya hay una caja abierta.");

            var turno = new Turno
            {
                UsuarioId = dto.UsuarioId,
                MontoBase = dto.MontoBase,
                Estado = "activo",
                FechaApertura = DateTime.Now,
                TotalVentas = 0,
                TotalGastos = 0
            };
            _context.Turnos.Add(turno);
            await _context.SaveChangesAsync();
            return await ObtenerPorId(turno.Id) ?? MapDto(turno);
        }

        public async Task<TurnoDto> Cerrar(TurnoCerrarDto dto)
        {
            var turno = await _context.Turnos.Include(t => t.Usuario).FirstOrDefaultAsync(t => t.Id == dto.Id);
            if (turno == null) throw new Exception("Turno no encontrado");
            if (turno.Estado.Contains("cerrado"))
                throw new Exception("Este turno ya fue cerrado.");
            if (dto.MontoFinal < 0) throw new Exception("El efectivo contado no puede ser negativo.");
            if (dto.MontoTransferencias < 0) throw new Exception("El total de transferencias no puede ser negativo.");

            // Cuadre calculado con las ventas reales del turno en este momento.
            var cuadre = await MapConMetodos(turno);

            turno.Estado = "cerrado";
            turno.FechaCierre = DateTime.Now;
            turno.MontoFinal = dto.MontoFinal;
            turno.Diferencia = dto.MontoFinal - cuadre.EfectivoEsperado;
            turno.VentasTransferencias = cuadre.VentasTransferencias;
            turno.MontoTransferencias = dto.MontoTransferencias;
            turno.DiferenciaTransferencias = dto.MontoTransferencias.HasValue
                ? dto.MontoTransferencias.Value - cuadre.VentasTransferencias
                : null;
            if (!string.IsNullOrWhiteSpace(dto.Notas)) turno.Notas = dto.Notas.Trim();

            await _context.SaveChangesAsync();
            return MapDto(turno, cuadre.VentasPorMetodo);
        }

        public async Task<bool> Eliminar(int id)
        {
            var t = await _context.Turnos.FindAsync(id);
            if (t == null) return false;
            _context.Turnos.Remove(t);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}