using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Infrastructure.Data.Configurations;

public class MovimientoStockConfiguration : IEntityTypeConfiguration<MovimientoStock>
{
    public void Configure(EntityTypeBuilder<MovimientoStock> builder)
    {
        builder.ToTable("MovimientosStock");

        builder.HasKey(movimiento => movimiento.Id);

        builder.Property(movimiento => movimiento.Fecha)
            .IsRequired();

        builder.Property(movimiento => movimiento.Tipo)
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(movimiento => movimiento.Cantidad)
            .IsRequired();

        builder.Property(movimiento => movimiento.StockAnterior)
            .IsRequired();

        builder.Property(movimiento => movimiento.StockNuevo)
            .IsRequired();

        builder.Property(movimiento => movimiento.Motivo)
            .HasMaxLength(240)
            .IsRequired();

        builder.Property(movimiento => movimiento.Referencia)
            .HasMaxLength(80);

        builder.HasOne(movimiento => movimiento.Producto)
            .WithMany(producto => producto.MovimientosStock)
            .HasForeignKey(movimiento => movimiento.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(movimiento => movimiento.Usuario)
            .WithMany(usuario => usuario.MovimientosStock)
            .HasForeignKey(movimiento => movimiento.UsuarioId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(movimiento => movimiento.Fecha);
        builder.HasIndex(movimiento => movimiento.ProductoId);
        builder.HasIndex(movimiento => movimiento.Tipo);
    }
}
