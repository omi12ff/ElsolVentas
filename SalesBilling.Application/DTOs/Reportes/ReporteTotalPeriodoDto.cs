namespace SalesBilling.Application.DTOs.Reportes;

public class ReporteTotalPeriodoDto
{
    public string Periodo { get; set; } = string.Empty;
    public int CantidadVentas { get; set; }
    public decimal TotalVendido { get; set; }
}
