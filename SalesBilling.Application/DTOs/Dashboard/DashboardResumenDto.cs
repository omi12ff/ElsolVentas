namespace SalesBilling.Application.DTOs.Dashboard;

public class DashboardResumenDto
{
    public decimal TotalVendido { get; set; }
    public int CantidadVentas { get; set; }
    public int TotalClientes { get; set; }
    public int TotalProductos { get; set; }
    public int TotalFacturas { get; set; }
    public int ProductosBajoStock { get; set; }
    public List<DashboardVentaDto> UltimasVentas { get; set; } = new();
    public List<DashboardProductoBajoStockDto> ProductosConBajoStock { get; set; } = new();
}
