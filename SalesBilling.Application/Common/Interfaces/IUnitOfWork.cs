using SalesBilling.Domain.Entities;

namespace SalesBilling.Application.Common.Interfaces;

public interface IUnitOfWork
{
    IRepository<Usuario> Usuarios { get; }
    IRepository<Cliente> Clientes { get; }
    IRepository<Producto> Productos { get; }
    IRepository<Categoria> Categorias { get; }
    IRepository<Venta> Ventas { get; }
    IRepository<DetalleVenta> DetallesVenta { get; }
    IRepository<Factura> Facturas { get; }
    IRepository<MovimientoStock> MovimientosStock { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
