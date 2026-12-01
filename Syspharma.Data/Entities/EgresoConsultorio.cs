using System;

namespace Syspharma.Data.Entities;

// Salida de dinero del consultorio. Es independiente de los gastos de la caja de ventas.
public class EgresoConsultorio
{
    public int Id { get; set; }
    public DateOnly Fecha { get; set; }
    public string Concepto { get; set; } = null!;
    public string Categoria { get; set; } = null!;
    public decimal Monto { get; set; }
    public int? MedicoId { get; set; }
    public string? Observaciones { get; set; }
    public int UsuarioId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public bool Anulado { get; set; }
    public DateTime? FechaAnulacion { get; set; }
    public string? MotivoAnulacion { get; set; }
    public int? UsuarioAnulacionId { get; set; }

    public virtual Medico? Medico { get; set; }
    public virtual Usuario Usuario { get; set; } = null!;
    public virtual Usuario? UsuarioAnulacion { get; set; }
}
