using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Infrastructure.Data.Configurations;

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.ToTable("Ventas");

        builder.HasKey(venta => venta.Id);

        builder.Property(venta => venta.Fecha)
            .IsRequired();

        builder.Property(venta => venta.Subtotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(venta => venta.IVA)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(venta => venta.Descuento)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(venta => venta.Total)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(venta => venta.Cliente)
            .WithMany(cliente => cliente.Ventas)
            .HasForeignKey(venta => venta.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(venta => venta.Usuario)
            .WithMany(usuario => usuario.Ventas)
            .HasForeignKey(venta => venta.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(venta => venta.Detalles)
            .WithOne(detalle => detalle.Venta)
            .HasForeignKey(detalle => detalle.VentaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
