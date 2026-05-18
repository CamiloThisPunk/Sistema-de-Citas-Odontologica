using System.ComponentModel.DataAnnotations;
using DentalClinic.Domain.Enums;

namespace DentalClinic.Domain.Entities;

public class Factura
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string NumeroFactura { get; set; } = string.Empty;

    [Required]
    public DateTime FechaEmision { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "El subtotal es obligatorio.")]
    [Range(0, 9999999.99)]
    public decimal Subtotal { get; set; }

    [Range(0, 100)]
    public decimal PorcentajeImpuesto { get; set; }

    [Required]
    [Range(0, 9999999.99)]
    public decimal Total { get; set; }

    [Required]
    public EstadoFactura Estado { get; set; } = EstadoFactura.Pendiente;

    // Foreign keys
    [Required(ErrorMessage = "El paciente es obligatorio.")]
    public int PacienteId { get; set; }

    // Navigation properties
    public Paciente Paciente { get; set; } = null!;
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
