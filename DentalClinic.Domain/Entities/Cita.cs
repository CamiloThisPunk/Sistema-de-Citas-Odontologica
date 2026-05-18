using System.ComponentModel.DataAnnotations;
using DentalClinic.Domain.Enums;

namespace DentalClinic.Domain.Entities;

public class Cita
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La fecha y hora de la cita es obligatoria.")]
    public DateTime FechaHora { get; set; }

    [StringLength(500)]
    public string? Notas { get; set; }

    [Required]
    public EstadoCita Estado { get; set; } = EstadoCita.Programada;

    // Foreign keys
    [Required(ErrorMessage = "El paciente es obligatorio.")]
    public int PacienteId { get; set; }

    [Required(ErrorMessage = "El servicio es obligatorio.")]
    public int ServicioId { get; set; }

    public int? FacturaId { get; set; }

    // Navigation properties
    public Paciente Paciente { get; set; } = null!;
    public Servicio Servicio { get; set; } = null!;
    public Factura? Factura { get; set; }
}
