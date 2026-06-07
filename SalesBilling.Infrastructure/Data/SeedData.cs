using Microsoft.EntityFrameworkCore;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Infrastructure.Data;

internal static class SeedData
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>().HasData(
            new
            {
                Id = 1,
                Nombre = "Administrador Demo",
                Email = "admin@salesbilling.local",
                PasswordHash = "PBKDF2$100000$U2FsZXNCaWxsaW5nLkFkbWluLlNlZWQuMjAyNg==$/bQB47URvHCvl501+it4ss6XInm4xR4xvXNYqi7MUPY=",
                Rol = "Administrador"
            },
            new
            {
                Id = 2,
                Nombre = "Vendedor Demo",
                Email = "vendedor@salesbilling.local",
                PasswordHash = "PBKDF2$100000$U2FsZXNCaWxsaW5nLlZlbmRlZG9yLlNlZWQuMjAyNg==$Px33r4m/NkBAsIv9ygqG2WMjfAn/q+Xwr53eIUcjTII=",
                Rol = "Vendedor"
            });

        modelBuilder.Entity<Cliente>().HasData(
            new
            {
                Id = 1,
                Nombre = "Cliente General",
                Documento = "4444444-4",
                Telefono = "0981000001",
                Email = "cliente.general@example.com",
                Direccion = "Asuncion"
            },
            new
            {
                Id = 2,
                Nombre = "Empresa Demo SA",
                Documento = "80012345-6",
                Telefono = "021555555",
                Email = "compras@empresademo.local",
                Direccion = "San Lorenzo"
            });

        modelBuilder.Entity<Categoria>().HasData(
            new { Id = 1, Nombre = "Alimentos" },
            new { Id = 2, Nombre = "Electronica" },
            new { Id = 3, Nombre = "Servicios" });

        modelBuilder.Entity<Producto>().HasData(
            new
            {
                Id = 1,
                Nombre = "Monitor 24 pulgadas",
                Descripcion = "Monitor LED Full HD",
                Precio = 1500000m,
                Stock = 12,
                CategoriaId = 2
            },
            new
            {
                Id = 2,
                Nombre = "Teclado mecanico",
                Descripcion = "Teclado mecanico compacto",
                Precio = 175000m,
                Stock = 8,
                CategoriaId = 2
            },
            new
            {
                Id = 3,
                Nombre = "Soporte tecnico",
                Descripcion = "Servicio de soporte por hora",
                Precio = 120000m,
                Stock = 100,
                CategoriaId = 3
            });

        modelBuilder.Entity<Venta>().HasData(
            new
            {
                Id = 1,
                ClienteId = 1,
                UsuarioId = 2,
                Fecha = new DateTime(2026, 1, 20, 10, 30, 0, DateTimeKind.Utc),
                Subtotal = 1850000m,
                IVA = 185000m,
                Descuento = 50000m,
                Total = 1985000m
            });

        modelBuilder.Entity<DetalleVenta>().HasData(
            new
            {
                Id = 1,
                VentaId = 1,
                ProductoId = 1,
                Cantidad = 1,
                PrecioUnitario = 1500000m,
                Subtotal = 1500000m
            },
            new
            {
                Id = 2,
                VentaId = 1,
                ProductoId = 2,
                Cantidad = 2,
                PrecioUnitario = 175000m,
                Subtotal = 350000m
            });

        modelBuilder.Entity<Factura>().HasData(
            new
            {
                Id = 1,
                VentaId = 1,
                NumeroFactura = "001-001-0000001",
                FechaEmision = new DateTime(2026, 1, 20, 10, 35, 0, DateTimeKind.Utc),
                Total = 1985000m,
                Estado = "Emitida"
            });
    }
}
