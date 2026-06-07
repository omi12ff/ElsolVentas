using System.ComponentModel.DataAnnotations;

namespace SalesBilling.Client.Models;

public class VentaDetalleCreateModel
{
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
}

public class VentaCreateModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente.")]
    public int ClienteId { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El descuento no puede ser negativo.")]
    public decimal Descuento { get; set; }

    public List<VentaDetalleCreateModel> Detalles { get; set; } = new();
}

public class VentaCartItemModel
{
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public int StockDisponible { get; set; }
    public decimal Subtotal => PrecioUnitario * Cantidad;
}

public class VentaDetalleModel
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class FacturaVentaModel
{
    public int Id { get; set; }
    public string NumeroFactura { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public class VentaModel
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
    public FacturaVentaModel? Factura { get; set; }
    public List<VentaDetalleModel> Detalles { get; set; } = new();
}
