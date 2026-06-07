namespace SalesBilling.Domain.Entities;

public class Venta
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int UsuarioId { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public decimal Subtotal { get; set; }
    public decimal IVA { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }

    public Cliente? Cliente { get; set; }
    public Usuario? Usuario { get; set; }
    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    public Factura? Factura { get; set; }
}
