namespace SalesBilling.Domain.Entities;

public class Factura
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public string NumeroFactura { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; } = DateTime.UtcNow;
    public decimal Total { get; set; }
    public string Estado { get; set; } = string.Empty;

    public Venta? Venta { get; set; }
}
