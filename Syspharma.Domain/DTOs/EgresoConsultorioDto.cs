using System;
using System.ComponentModel.DataAnnotations;

namespace Syspharma.Domain.DTOs
{
    public class EgresoConsultorioDto
    {
        public int Id { get; set; }
        public DateOnly Fecha { get; set; }
        public string Concepto { get; set; } = "";
        public string Categoria { get; set; } = "";
        public decimal Monto { get; set; }
        public int? MedicoId { get; set; }
        public string? MedicoNombre { get; set; }
        public string? Observaciones { get; set; }
        public string UsuarioNombre { get; set; } = "";
        public DateTime FechaCreacion { get; set; }
        public bool Anulado { get; set; }
        public DateTime? FechaAnulacion { get; set; }
        public string? MotivoAnulacion { get; set; }
        public string? UsuarioAnulacionNombre { get; set; }
    }

    public class EgresoConsultorioGuardarDto
    {
        [Required(ErrorMessage = "La fecha del egreso es obligatoria.")]
        public DateOnly? Fecha { get; set; }

        [Required(ErrorMessage = "El concepto del egreso es obligatorio.")]
        [StringLength(150, ErrorMessage = "El concepto no puede superar los 150 caracteres.")]
        public string Concepto { get; set; } = "";

        [Required(ErrorMessage = "La categoría del egreso es obligatoria.")]
        [StringLength(50, ErrorMessage = "La categoría no puede superar los 50 caracteres.")]
        public string Categoria { get; set; } = "";

        [Range(0.01, 9999999999, ErrorMessage = "El monto debe ser mayor que cero y no superar 9.999.999.999.")]
        public decimal Monto { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El médico seleccionado no es válido.")]
        public int? MedicoId { get; set; }

        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
        public string? Observaciones { get; set; }
    }

    public class EgresoConsultorioAnularDto
    {
        [Required(ErrorMessage = "El motivo de la anulación es obligatorio.")]
        [StringLength(250, ErrorMessage = "El motivo no puede superar los 250 caracteres.")]
        public string Motivo { get; set; } = "";
    }
}
