using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Infrastructure.Data.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos");

        builder.HasKey(producto => producto.Id);

        builder.Property(producto => producto.Nombre)
            .HasMaxLength(140)
            .IsRequired();

        builder.Property(producto => producto.Descripcion)
            .HasMaxLength(500);

        builder.Property(producto => producto.Precio)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(producto => producto.Stock)
            .IsRequired();

        builder.HasOne(producto => producto.Categoria)
            .WithMany(categoria => categoria.Productos)
            .HasForeignKey(producto => producto.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
