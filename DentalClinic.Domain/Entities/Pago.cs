using System.ComponentModel.DataAnnotations;
using DentalClinic.Domain.Enums;

namespace DentalClinic.Domain.Entities;

public class Pago
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El monto es obligatorio.")]
    [Range(0.01, 9999999.99, ErrorMessage = "El monto debe estar entre 0.01 y 9,999,999.99.")]
    public decimal Monto { get; set; }

    [Required]
    public DateTime FechaPago { get; set; } = DateTime.UtcNow;

    [Required]
    public MetodoPago MetodoPago { get; set; }

    [StringLength(250)]
    public string? Referencia { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }

    // Foreign keys
    [Required(ErrorMessage = "La factura es obligatoria.")]
    public int FacturaId { get; set; }

    // Navigation properties
    public Factura Factura { get; set; } = null!;
}
