using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Infrastructure.Data.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(usuario => usuario.Id);

        builder.Property(usuario => usuario.Nombre)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(usuario => usuario.Email)
            .HasMaxLength(160)
            .IsRequired();

        builder.HasIndex(usuario => usuario.Email)
            .IsUnique();

        builder.Property(usuario => usuario.PasswordHash)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(usuario => usuario.Rol)
            .HasMaxLength(40)
            .IsRequired();
    }
}
