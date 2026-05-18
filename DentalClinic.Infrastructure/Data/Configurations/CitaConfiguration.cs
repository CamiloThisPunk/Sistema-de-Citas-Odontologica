using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DentalClinic.Domain.Entities;

namespace DentalClinic.Infrastructure.Data.Configurations;

public class CitaConfiguration : IEntityTypeConfiguration<Cita>
{
    public void Configure(EntityTypeBuilder<Cita> builder)
    {
        builder.ToTable("Citas");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.FechaHora)
            .IsRequired();

        builder.Property(c => c.Notas)
            .HasMaxLength(500);

        builder.Property(c => c.Estado)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(c => c.PacienteId)
            .IsRequired();

        builder.Property(c => c.ServicioId)
            .IsRequired();

        // Relationship Cita -> Factura (optional)
        builder.HasOne(c => c.Factura)
            .WithMany(f => f.Citas)
            .HasForeignKey(c => c.FacturaId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(c => c.FechaHora);
        builder.HasIndex(c => c.PacienteId);
        builder.HasIndex(c => c.Estado);
    }
}
