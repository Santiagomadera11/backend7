using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Syspharma.API.Filters;
using Syspharma.Business.Services;
using Syspharma.Domain.DTOs;

namespace Syspharma.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [RequirePermission("appointments.finance")]
    public class EgresoConsultorioController : ControllerBase
    {
        private readonly IEgresoConsultorioService _service;
        public EgresoConsultorioController(IEgresoConsultorioService service) => _service = service;

        private int UsuarioId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos() => Ok(await _service.ObtenerTodos());

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] EgresoConsultorioGuardarDto dto)
        {
            try { return Ok(await _service.Crear(dto, UsuarioId)); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] EgresoConsultorioGuardarDto dto)
        {
            try { return Ok(await _service.Actualizar(id, dto)); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPatch("{id}/anular")]
        public async Task<IActionResult> Anular(int id, [FromBody] EgresoConsultorioAnularDto dto)
        {
            try { return Ok(await _service.Anular(id, dto.Motivo, UsuarioId)); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}
