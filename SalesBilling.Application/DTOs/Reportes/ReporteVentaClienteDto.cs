namespace SalesBilling.Application.DTOs.Reportes;

public class ReporteVentaClienteDto
{
    public int ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public int CantidadVentas { get; set; }
    public decimal TotalVendido { get; set; }
}
