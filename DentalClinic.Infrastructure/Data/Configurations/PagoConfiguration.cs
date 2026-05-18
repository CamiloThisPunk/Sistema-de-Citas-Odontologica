using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DentalClinic.Domain.Entities;

namespace DentalClinic.Infrastructure.Data.Configurations;

public class PagoConfiguration : IEntityTypeConfiguration<Pago>
{
    public void Configure(EntityTypeBuilder<Pago> builder)
    {
        builder.ToTable("Pagos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Monto)
            .IsRequired()
            .HasPrecision(12, 2);

        builder.Property(p => p.FechaPago)
            .IsRequired();

        builder.Property(p => p.MetodoPago)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.Referencia)
            .HasMaxLength(250);

        builder.Property(p => p.Observaciones)
            .HasMaxLength(500);

        builder.Property(p => p.FacturaId)
            .IsRequired();

        // Indexes
        builder.HasIndex(p => p.FechaPago);
        builder.HasIndex(p => p.FacturaId);
    }
}
