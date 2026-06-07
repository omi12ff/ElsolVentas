namespace SalesBilling.Application.DTOs.Ventas;

public class VentaDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public decimal Subtotal { get; set; }
    public decimal IVA { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }
    public FacturaVentaDto? Factura { get; set; }
    public List<DetalleVentaDto> Detalles { get; set; } = new();
}
