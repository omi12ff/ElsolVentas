using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.DTOs.Dashboard;

namespace SalesBilling.Application.Services;

public class DashboardService : IDashboardService
{
    private const int DefaultLowStockThreshold = 5;
    private const int DefaultLatestSalesCount = 5;
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardResumenDto> GetResumenAsync(
        int lowStockThreshold = DefaultLowStockThreshold,
        int latestSalesCount = DefaultLatestSalesCount,
        CancellationToken cancellationToken = default)
    {
        var threshold = lowStockThreshold <= 0 ? DefaultLowStockThreshold : lowStockThreshold;
        var salesCount = latestSalesCount <= 0 ? DefaultLatestSalesCount : latestSalesCount;

        var ventas = await _unitOfWork.Ventas.GetAllAsync(cancellationToken);
        var facturas = await _unitOfWork.Facturas.GetAllAsync(cancellationToken);
        var clientes = await _unitOfWork.Clientes.GetAllAsync(cancellationToken);
        var productos = await _unitOfWork.Productos.GetAllAsync(cancellationToken);
        var categorias = await _unitOfWork.Categorias.GetAllAsync(cancellationToken);

        var clientesById = clientes.ToDictionary(cliente => cliente.Id);
        var facturasByVentaId = facturas.ToDictionary(factura => factura.VentaId);
        var categoriasById = categorias.ToDictionary(categoria => categoria.Id);
        var activeSaleIds = facturas
            .Where(factura => !factura.Estado.Equals("Anulada", StringComparison.OrdinalIgnoreCase))
            .Select(factura => factura.VentaId)
            .ToHashSet();
        var activeSales = ventas
            .Where(venta => activeSaleIds.Contains(venta.Id))
            .ToList();

        var lowStockProducts = productos
            .Where(producto => producto.Stock <= threshold)
            .OrderBy(producto => producto.Stock)
            .ThenBy(producto => producto.Nombre)
            .Select(producto => new DashboardProductoBajoStockDto
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                CategoriaNombre = categoriasById.TryGetValue(producto.CategoriaId, out var categoria)
                    ? categoria.Nombre
                    : "Sin categoria",
                Precio = producto.Precio,
                Stock = producto.Stock
            })
            .ToList();

        var latestSales = activeSales
            .OrderByDescending(venta => venta.Fecha)
            .Take(salesCount)
            .Select(venta =>
            {
                facturasByVentaId.TryGetValue(venta.Id, out var factura);
                clientesById.TryGetValue(venta.ClienteId, out var cliente);

                return new DashboardVentaDto
                {
                    VentaId = venta.Id,
                    FacturaId = factura?.Id ?? 0,
                    NumeroFactura = factura?.NumeroFactura ?? "Sin factura",
                    ClienteNombre = cliente?.Nombre ?? "Cliente no encontrado",
                    Fecha = venta.Fecha,
                    Total = venta.Total,
                    Estado = factura?.Estado ?? string.Empty
                };
            })
            .ToList();

        return new DashboardResumenDto
        {
            TotalVendido = activeSales.Sum(venta => venta.Total),
            CantidadVentas = activeSales.Count,
            TotalClientes = clientes.Count,
            TotalProductos = productos.Count,
            TotalFacturas = facturas.Count,
            ProductosBajoStock = lowStockProducts.Count,
            UltimasVentas = latestSales,
            ProductosConBajoStock = lowStockProducts
        };
    }
}
