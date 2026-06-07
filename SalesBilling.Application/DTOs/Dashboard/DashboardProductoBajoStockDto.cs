namespace SalesBilling.Application.DTOs.Dashboard;

public class DashboardProductoBajoStockDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CategoriaNombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}
