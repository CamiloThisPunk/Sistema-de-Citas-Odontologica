using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DentalClinic.Domain.Entities;

namespace DentalClinic.Infrastructure.Data.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.ToTable("Facturas");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.NumeroFactura)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(f => f.FechaEmision)
            .IsRequired();

        builder.Property(f => f.Subtotal)
            .IsRequired()
            .HasPrecision(12, 2);

        builder.Property(f => f.PorcentajeImpuesto)
            .HasPrecision(5, 2);

        builder.Property(f => f.Total)
            .IsRequired()
            .HasPrecision(12, 2);

        builder.Property(f => f.Estado)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(25);

        builder.Property(f => f.PacienteId)
            .IsRequired();

        // Relationships
        builder.HasMany(f => f.Pagos)
            .WithOne(p => p.Factura)
            .HasForeignKey(p => p.FacturaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(f => f.NumeroFactura)
            .IsUnique();

        builder.HasIndex(f => f.FechaEmision);
        builder.HasIndex(f => f.Estado);
    }
}
