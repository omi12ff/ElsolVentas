using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Infrastructure.Data.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.ToTable("Facturas");

        builder.HasKey(factura => factura.Id);

        builder.Property(factura => factura.NumeroFactura)
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(factura => factura.NumeroFactura)
            .IsUnique();

        builder.Property(factura => factura.FechaEmision)
            .IsRequired();

        builder.Property(factura => factura.Total)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(factura => factura.Estado)
            .HasMaxLength(40)
            .IsRequired();

        builder.HasIndex(factura => factura.VentaId)
            .IsUnique();

        builder.HasOne(factura => factura.Venta)
            .WithOne(venta => venta.Factura)
            .HasForeignKey<Factura>(factura => factura.VentaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
