using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syspharma.API.Filters;
using Syspharma.Data.Context;
using Syspharma.Data.Entities;

namespace Syspharma.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ViaAdministracionController : ControllerBase
    {
        private readonly SyspharmaContext _context;
        public ViaAdministracionController(SyspharmaContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var vias = await _context.ViasAdministracion
                .OrderBy(v => v.Nombre)
                .Select(v => new { v.Id, v.Nombre })
                .ToListAsync();
            return Ok(vias);
        }

        [HttpPost]
        [RequirePermission("config.admin_routes.create")]
        public async Task<IActionResult> Crear([FromBody] ViaAdministracionDto dto)
        {
            var nombre = (dto.Nombre ?? "").Trim();
            var error = await Validar(nombre, null);
            if (error != null) return BadRequest(new { message = error });

            var via = new ViaAdministracion { Nombre = nombre, FechaCreacion = DateTime.Now };
            _context.ViasAdministracion.Add(via);
            await _context.SaveChangesAsync();
            return Ok(new { via.Id, via.Nombre });
        }

        [HttpPut]
        [RequirePermission("config.admin_routes.edit")]
        public async Task<IActionResult> Actualizar([FromBody] ViaAdministracionUpdateDto dto)
        {
            var via = await _context.ViasAdministracion.FindAsync(dto.Id);
            if (via == null) return NotFound(new { message = "Vía de administración no encontrada" });

            var nombre = (dto.Nombre ?? "").Trim();
            var error = await Validar(nombre, dto.Id);
            if (error != null) return BadRequest(new { message = error });

            // Los productos guardan el nombre: se renombran también.
            var anterior = via.Nombre;
            var medicamentos = await _context.ProductoMedicamentos.Where(m => m.ViaAdministracion == anterior).ToListAsync();
            foreach (var m in medicamentos) m.ViaAdministracion = nombre;
            via.Nombre = nombre;
            await _context.SaveChangesAsync();
            return Ok(new { via.Id, via.Nombre });
        }

        [HttpDelete("{id}")]
        [RequirePermission("config.admin_routes.delete")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var via = await _context.ViasAdministracion.FindAsync(id);
            if (via == null) return NotFound(new { message = "Vía de administración no encontrada" });

            var enUso = await _context.ProductoMedicamentos.CountAsync(m => m.ViaAdministracion == via.Nombre);
            if (enUso > 0)
                return BadRequest(new { message = $"No se puede eliminar: la usan {enUso} producto(s). Cámbiales la vía primero." });

            _context.ViasAdministracion.Remove(via);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Eliminada correctamente" });
        }

        private async Task<string?> Validar(string nombre, int? id)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return "El nombre es obligatorio";
            if (nombre.Length > 50) return "El nombre no puede superar los 50 caracteres";
            var lower = nombre.ToLower();
            if (await _context.ViasAdministracion.AnyAsync(v => v.Nombre.ToLower() == lower && v.Id != id))
                return "Ya existe una vía de administración con ese nombre";
            return null;
        }
    }

    public class ViaAdministracionDto
    {
        public string? Nombre { get; set; }
    }

    public class ViaAdministracionUpdateDto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
    }
}
