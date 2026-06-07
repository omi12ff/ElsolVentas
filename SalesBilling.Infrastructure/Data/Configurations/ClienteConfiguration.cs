using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Infrastructure.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        builder.HasKey(cliente => cliente.Id);

        builder.Property(cliente => cliente.Nombre)
            .HasMaxLength(140)
            .IsRequired();

        builder.Property(cliente => cliente.Documento)
            .HasMaxLength(40)
            .IsRequired();

        builder.HasIndex(cliente => cliente.Documento)
            .IsUnique();

        builder.Property(cliente => cliente.Telefono)
            .HasMaxLength(40);

        builder.Property(cliente => cliente.Email)
            .HasMaxLength(160);

        builder.Property(cliente => cliente.Direccion)
            .HasMaxLength(240);
    }
}
