namespace SalesBilling.Application.DTOs.Reportes;

public class ReporteVentaResumenDto
{
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public int? ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public int CantidadVentas { get; set; }
    public decimal TotalVendido { get; set; }
    public decimal PromedioVenta { get; set; }
    public List<ReporteVentaClienteDto> VentasPorCliente { get; set; } = new();
    public List<ReporteProductoVendidoDto> ProductosMasVendidos { get; set; } = new();
    public List<ReporteTotalPeriodoDto> TotalesPorDia { get; set; } = new();
    public List<ReporteTotalPeriodoDto> TotalesPorMes { get; set; } = new();
}
