namespace SalesBilling.Client.Models;

public class DashboardProductoBajoStockModel
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CategoriaNombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}

public class DashboardVentaModel
{
    public int VentaId { get; set; }
    public int FacturaId { get; set; }
    public string NumeroFactura { get; set; } = string.Empty;
    public string ClienteNombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public class DashboardResumenModel
{
    public decimal TotalVendido { get; set; }
    public int CantidadVentas { get; set; }
    public int TotalClientes { get; set; }
    public int TotalProductos { get; set; }
    public int TotalFacturas { get; set; }
    public int ProductosBajoStock { get; set; }
    public List<DashboardVentaModel> UltimasVentas { get; set; } = new();
    public List<DashboardProductoBajoStockModel> ProductosConBajoStock { get; set; } = new();
}
