using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syspharma.Data.Context;
using Syspharma.Data.Entities;
using Syspharma.API.Filters;

namespace Syspharma.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class ConfiguracionController : ControllerBase
{
    private readonly SyspharmaContext _context;
    public ConfiguracionController(SyspharmaContext context) => _context = context;

    // Datos del negocio que salen en la factura.
    private static readonly string[] ClavesNegocio =
        { "nombre", "nit", "direccion", "telefono", "correo", "titulo", "pie" };

    [HttpGet("negocio")]
    public async Task<IActionResult> GetNegocio()
    {
        var claves = ClavesNegocio.Select(c => "negocio." + c).ToList();
        var valores = await _context.Configuraciones
            .Where(c => claves.Contains(c.Clave))
            .ToDictionaryAsync(c => c.Clave.Substring("negocio.".Length), c => c.Valor);
        return Ok(ClavesNegocio.ToDictionary(c => c, c => valores.GetValueOrDefault(c, "")));
    }

    [HttpPut("negocio")]
    [RequirePermission("system.roles")]
    public async Task<IActionResult> UpdateNegocio([FromBody] Dictionary<string, string?> datos)
    {
        foreach (var (clave, valorRecibido) in datos)
        {
            if (!ClavesNegocio.Contains(clave)) return BadRequest(new { message = $"Dato no permitido: {clave}" });
            var valor = (valorRecibido ?? "").Trim();
            if (valor.Length > 500) return BadRequest(new { message = $"El dato '{clave}' es demasiado largo." });
            var config = await _context.Configuraciones.FirstOrDefaultAsync(c => c.Clave == "negocio." + clave);
            if (config == null)
                _context.Configuraciones.Add(new Configuracion { Clave = "negocio." + clave, Valor = valor, FechaActualizacion = DateTime.Now });
            else
            {
                config.Valor = valor;
                config.FechaActualizacion = DateTime.Now;
            }
        }
        await _context.SaveChangesAsync();
        return await GetNegocio();
    }

    [HttpGet("{clave}")]
    public async Task<IActionResult> Get(string clave)
    {
        var config = await _context.Configuraciones
            .FirstOrDefaultAsync(c => c.Clave == clave);
        if (config == null) return NotFound();
        return Ok(new { config.Clave, config.Valor, config.Descripcion });
    }

    [HttpPut("{clave}")]
    public async Task<IActionResult> Update(string clave, [FromBody] string valor)
    {
        var config = await _context.Configuraciones
            .FirstOrDefaultAsync(c => c.Clave == clave);
        if (config == null)
        {
            config = new Configuracion { Clave = clave, Valor = valor, FechaActualizacion = DateTime.Now };
            _context.Configuraciones.Add(config);
        }
        else
        {
            config.Valor = valor;
            config.FechaActualizacion = DateTime.Now;
        }
        await _context.SaveChangesAsync();
        return Ok(new { config.Clave, config.Valor });
    }
}