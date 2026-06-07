namespace SalesBilling.Client.Models;

public class ReporteVentaClienteModel
{
    public int ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public int CantidadVentas { get; set; }
    public decimal TotalVendido { get; set; }
}

public class ReporteProductoVendidoModel
{
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public int CantidadVendida { get; set; }
    public decimal TotalVendido { get; set; }
}

public class ReporteTotalPeriodoModel
{
    public string Periodo { get; set; } = string.Empty;
    public int CantidadVentas { get; set; }
    public decimal TotalVendido { get; set; }
}

public class ReporteVentaResumenModel
{
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public int? ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public int CantidadVentas { get; set; }
    public decimal TotalVendido { get; set; }
    public decimal PromedioVenta { get; set; }
    public List<ReporteVentaClienteModel> VentasPorCliente { get; set; } = new();
    public List<ReporteProductoVendidoModel> ProductosMasVendidos { get; set; } = new();
    public List<ReporteTotalPeriodoModel> TotalesPorDia { get; set; } = new();
    public List<ReporteTotalPeriodoModel> TotalesPorMes { get; set; } = new();
}
