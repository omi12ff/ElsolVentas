using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Domain.Entities;
using SalesBilling.Infrastructure.Data;

namespace SalesBilling.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly SalesBillingDbContext _context;

    public UnitOfWork(SalesBillingDbContext context)
    {
        _context = context;

        Usuarios = new Repository<Usuario>(_context);
        Clientes = new Repository<Cliente>(_context);
        Productos = new Repository<Producto>(_context);
        Categorias = new Repository<Categoria>(_context);
        Ventas = new Repository<Venta>(_context);
        DetallesVenta = new Repository<DetalleVenta>(_context);
        Facturas = new Repository<Factura>(_context);
        MovimientosStock = new Repository<MovimientoStock>(_context);
    }

    public IRepository<Usuario> Usuarios { get; }
    public IRepository<Cliente> Clientes { get; }
    public IRepository<Producto> Productos { get; }
    public IRepository<Categoria> Categorias { get; }
    public IRepository<Venta> Ventas { get; }
    public IRepository<DetalleVenta> DetallesVenta { get; }
    public IRepository<Factura> Facturas { get; }
    public IRepository<MovimientoStock> MovimientosStock { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
