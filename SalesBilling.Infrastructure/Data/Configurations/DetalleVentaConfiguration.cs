using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Infrastructure.Data.Configurations;

public class DetalleVentaConfiguration : IEntityTypeConfiguration<DetalleVenta>
{
    public void Configure(EntityTypeBuilder<DetalleVenta> builder)
    {
        builder.ToTable("DetallesVenta");

        builder.HasKey(detalle => detalle.Id);

        builder.Property(detalle => detalle.Cantidad)
            .IsRequired();

        builder.Property(detalle => detalle.PrecioUnitario)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(detalle => detalle.Subtotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(detalle => detalle.Producto)
            .WithMany(producto => producto.DetallesVenta)
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
