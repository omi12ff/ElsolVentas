using SalesBilling.Application.DTOs.Reportes;

namespace SalesBilling.Application.Common.Interfaces;

public interface IReporteService
{
    Task<ReporteVentaResumenDto> GetVentasAsync(
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        int? clienteId = null,
        int topProductos = 10,
        CancellationToken cancellationToken = default);

    Task<byte[]> ExportVentasPdfAsync(
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        int? clienteId = null,
        CancellationToken cancellationToken = default);

    Task<byte[]> ExportVentasExcelAsync(
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        int? clienteId = null,
        CancellationToken cancellationToken = default);
}
