namespace SalesBilling.Application.DTOs.Dashboard;

public class DashboardVentaDto
{
    public int VentaId { get; set; }
    public int FacturaId { get; set; }
    public string NumeroFactura { get; set; } = string.Empty;
    public string ClienteNombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = string.Empty;
}
