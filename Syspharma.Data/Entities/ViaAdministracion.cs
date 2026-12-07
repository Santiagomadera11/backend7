using System;

namespace Syspharma.Data.Entities;

public class ViaAdministracion
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public DateTime? FechaCreacion { get; set; }
}
