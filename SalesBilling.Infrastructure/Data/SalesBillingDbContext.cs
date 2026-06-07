using Microsoft.EntityFrameworkCore;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Infrastructure.Data;

public class SalesBillingDbContext : DbContext
{
    public SalesBillingDbContext(DbContextOptions<SalesBillingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<MovimientoStock> MovimientosStock => Set<MovimientoStock>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SalesBillingDbContext).Assembly);
        SeedData.Apply(modelBuilder);
    }
}
