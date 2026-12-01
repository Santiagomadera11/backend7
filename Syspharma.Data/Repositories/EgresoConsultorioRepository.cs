using Microsoft.EntityFrameworkCore;
using Syspharma.Data.Context;
using Syspharma.Data.Entities;
using Syspharma.Domain.DTOs;

namespace Syspharma.Data.Repositories
{
    public interface IEgresoConsultorioRepository
    {
        Task<List<EgresoConsultorioDto>> ObtenerTodos();
        Task<EgresoConsultorioDto> Crear(EgresoConsultorioGuardarDto dto, int usuarioId);
        Task<EgresoConsultorioDto> Actualizar(int id, EgresoConsultorioGuardarDto dto);
        Task<EgresoConsultorioDto> Anular(int id, string motivo, int usuarioId);
    }

    public class EgresoConsultorioRepository : IEgresoConsultorioRepository
    {
        private readonly SyspharmaContext _context;
        public EgresoConsultorioRepository(SyspharmaContext context) => _context = context;

        private IQueryable<EgresoConsultorio> Consulta() =>
            _context.EgresosConsultorio
                .Include(e => e.Medico)
                .Include(e => e.Usuario)
                .Include(e => e.UsuarioAnulacion);

        private static EgresoConsultorioDto MapDto(EgresoConsultorio e) => new()
        {
            Id = e.Id,
            Fecha = e.Fecha,
            Concepto = e.Concepto,
            Categoria = e.Categoria,
            Monto = e.Monto,
            MedicoId = e.MedicoId,
            MedicoNombre = e.Medico?.Nombre,
            Observaciones = e.Observaciones,
            UsuarioNombre = e.Usuario?.Nombre ?? "",
            FechaCreacion = e.FechaCreacion,
            Anulado = e.Anulado,
            FechaAnulacion = e.FechaAnulacion,
            MotivoAnulacion = e.MotivoAnulacion,
            UsuarioAnulacionNombre = e.UsuarioAnulacion?.Nombre
        };

        private async Task<EgresoConsultorio> Buscar(int id) =>
            await Consulta().FirstOrDefaultAsync(e => e.Id == id)
            ?? throw new Exception("El egreso no existe.");

        private async Task Aplicar(EgresoConsultorio egreso, EgresoConsultorioGuardarDto dto)
        {
            var concepto = dto.Concepto.Trim();
            var categoria = dto.Categoria.Trim();
            if (concepto == "" || categoria == "")
                throw new Exception("El concepto y la categoría son obligatorios.");
            if (dto.Fecha > DateOnly.FromDateTime(DateTime.Today))
                throw new Exception("La fecha del egreso no puede ser futura.");
            if (dto.MedicoId.HasValue && !await _context.Medicos.AnyAsync(m => m.Id == dto.MedicoId.Value))
                throw new Exception("El médico seleccionado no existe.");

            egreso.Fecha = dto.Fecha!.Value;
            egreso.Concepto = concepto;
            egreso.Categoria = categoria;
            egreso.Monto = Math.Round(dto.Monto, 2);
            egreso.MedicoId = dto.MedicoId;
            egreso.Observaciones = string.IsNullOrWhiteSpace(dto.Observaciones) ? null : dto.Observaciones.Trim();
        }

        public async Task<List<EgresoConsultorioDto>> ObtenerTodos() =>
            (await Consulta()
                .AsNoTracking()
                .OrderByDescending(e => e.Fecha)
                .ThenByDescending(e => e.Id)
                .ToListAsync())
            .Select(MapDto).ToList();

        public async Task<EgresoConsultorioDto> Crear(EgresoConsultorioGuardarDto dto, int usuarioId)
        {
            var egreso = new EgresoConsultorio { UsuarioId = usuarioId, FechaCreacion = DateTime.Now };
            await Aplicar(egreso, dto);
            _context.EgresosConsultorio.Add(egreso);
            await _context.SaveChangesAsync();
            return MapDto(await Buscar(egreso.Id));
        }

        public async Task<EgresoConsultorioDto> Actualizar(int id, EgresoConsultorioGuardarDto dto)
        {
            var egreso = await Buscar(id);
            if (egreso.Anulado)
                throw new Exception("No se puede editar un egreso anulado.");
            await Aplicar(egreso, dto);
            await _context.SaveChangesAsync();
            return MapDto(await Buscar(id));
        }

        public async Task<EgresoConsultorioDto> Anular(int id, string motivo, int usuarioId)
        {
            var egreso = await Buscar(id);
            if (egreso.Anulado)
                throw new Exception("El egreso ya está anulado.");
            if (string.IsNullOrWhiteSpace(motivo))
                throw new Exception("El motivo de la anulación es obligatorio.");
            egreso.Anulado = true;
            egreso.FechaAnulacion = DateTime.Now;
            egreso.MotivoAnulacion = motivo.Trim();
            egreso.UsuarioAnulacionId = usuarioId;
            await _context.SaveChangesAsync();
            return MapDto(await Buscar(id));
        }
    }
}
