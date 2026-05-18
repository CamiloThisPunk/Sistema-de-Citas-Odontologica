using System.ComponentModel.DataAnnotations;
using DentalClinic.Domain.Enums;

namespace DentalClinic.Web.DTOs;

// ── List / Detail ──────────────────────────────────────────────────────────────

public class CitaListDto
{
    public int Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string? Notas { get; set; }
    public EstadoCita Estado { get; set; }
    public int PacienteId { get; set; }
    public string NombrePaciente { get; set; } = string.Empty;
    public int ServicioId { get; set; }
    public string NombreServicio { get; set; } = string.Empty;
    public int DuracionMinutos { get; set; }
    public decimal PrecioServicio { get; set; }
    public int? FacturaId { get; set; }
    public DateTime FechaFin => FechaHora.AddMinutes(DuracionMinutos);
}

// ── Create / Edit form ─────────────────────────────────────────────────────────

public class CitaFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La fecha y hora es obligatoria.")]
    [Display(Name = "Fecha y Hora")]
    public DateTime FechaHora { get; set; } = DateTime.Today.AddHours(9);

    [StringLength(500)]
    [Display(Name = "Notas / Observaciones")]
    public string? Notas { get; set; }

    [Required(ErrorMessage = "El paciente es obligatorio.")]
    [Display(Name = "Paciente")]
    public int PacienteId { get; set; }

    [Required(ErrorMessage = "El servicio es obligatorio.")]
    [Display(Name = "Servicio")]
    public int ServicioId { get; set; }
}

// ── Cancel ─────────────────────────────────────────────────────────────────────

public class CitaCancelDto
{
    public int Id { get; set; }

    [StringLength(500)]
    [Display(Name = "Motivo de cancelación")]
    public string? Motivo { get; set; }
}
