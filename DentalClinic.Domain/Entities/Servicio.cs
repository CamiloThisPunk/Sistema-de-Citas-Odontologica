using System.ComponentModel.DataAnnotations;

namespace DentalClinic.Domain.Entities;

public class Servicio
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del servicio es obligatorio.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(0.01, 999999.99, ErrorMessage = "El precio debe estar entre 0.01 y 999,999.99.")]
    public decimal Precio { get; set; }

    [Required(ErrorMessage = "La duración es obligatoria.")]
    [Range(5, 480, ErrorMessage = "La duración debe estar entre 5 y 480 minutos.")]
    public int DuracionMinutos { get; set; }

    public bool Activo { get; set; } = true;

    // Navigation properties
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}
