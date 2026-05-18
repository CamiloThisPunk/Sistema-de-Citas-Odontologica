using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DentalClinic.Domain.Entities;

namespace DentalClinic.Infrastructure.Data.Configurations;

public class ServicioConfiguration : IEntityTypeConfiguration<Servicio>
{
    public void Configure(EntityTypeBuilder<Servicio> builder)
    {
        builder.ToTable("Servicios");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Descripcion)
            .HasMaxLength(500);

        builder.Property(s => s.Precio)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(s => s.DuracionMinutos)
            .IsRequired();

        builder.Property(s => s.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        // Relationships
        builder.HasMany(s => s.Citas)
            .WithOne(c => c.Servicio)
            .HasForeignKey(c => c.ServicioId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(s => s.Nombre);
    }
}
