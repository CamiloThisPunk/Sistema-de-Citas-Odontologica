using System.ComponentModel.DataAnnotations;
using DentalClinic.Domain.Enums;

namespace DentalClinic.Web.DTOs;

// ── Factura ────────────────────────────────────────────────────────────────────

public class FacturaListDto
{
    public int Id { get; set; }
    public string NumeroFactura { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public decimal Subtotal { get; set; }
    public decimal PorcentajeImpuesto { get; set; }
    public decimal Total { get; set; }
    public EstadoFactura Estado { get; set; }
    public int PacienteId { get; set; }
    public string NombrePaciente { get; set; } = string.Empty;
    public int TotalPagos { get; set; }
    public decimal MontoPagado { get; set; }
    public decimal SaldoPendiente => Total - MontoPagado;
}

public class FacturaFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El paciente es obligatorio.")]
    [Display(Name = "Paciente")]
    public int PacienteId { get; set; }

    [Display(Name = "Impuesto (%)")]
    [Range(0, 100, ErrorMessage = "El porcentaje de impuesto debe estar entre 0 y 100.")]
    public decimal PorcentajeImpuesto { get; set; } = 15;

    /// <summary>IDs of Citas to attach to this invoice.</summary>
    [Display(Name = "Citas a facturar")]
    public List<int> CitaIds { get; set; } = new();
}

public class FacturaDetailDto : FacturaListDto
{
    public List<CitaListDto> Citas { get; set; } = new();
    public List<PagoListDto> Pagos { get; set; } = new();
}

// ── Pago ───────────────────────────────────────────────────────────────────────

public class PagoListDto
{
    public int Id { get; set; }
    public decimal Monto { get; set; }
    public DateTime FechaPago { get; set; }
    public MetodoPago MetodoPago { get; set; }
    public string? Referencia { get; set; }
    public string? Observaciones { get; set; }
    public int FacturaId { get; set; }
}

public class PagoFormDto
{
    public int FacturaId { get; set; }
    public string NumeroFactura { get; set; } = string.Empty;
    public decimal SaldoPendiente { get; set; }

    [Required(ErrorMessage = "El monto es obligatorio.")]
    [Range(0.01, 9999999.99, ErrorMessage = "El monto debe ser mayor a 0.")]
    [Display(Name = "Monto")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "El método de pago es obligatorio.")]
    [Display(Name = "Método de Pago")]
    public MetodoPago MetodoPago { get; set; }

    [StringLength(250)]
    [Display(Name = "Referencia / No. Transacción")]
    public string? Referencia { get; set; }

    [StringLength(500)]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }
}
