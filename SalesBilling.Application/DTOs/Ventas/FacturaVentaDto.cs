namespace SalesBilling.Application.DTOs.Ventas;

public class FacturaVentaDto
{
    public int Id { get; set; }
    public string NumeroFactura { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = string.Empty;
}
