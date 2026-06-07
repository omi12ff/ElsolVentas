namespace SalesBilling.Application.DTOs.Reportes;

public class ReporteProductoVendidoDto
{
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public int CantidadVendida { get; set; }
    public decimal TotalVendido { get; set; }
}
