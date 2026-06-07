using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.Common.Models;
using SalesBilling.Application.DTOs.Reportes;

namespace SalesBilling.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ReportesController : ControllerBase
{
    private readonly IReporteService _reporteService;

    public ReportesController(IReporteService reporteService)
    {
        _reporteService = reporteService;
    }

    [HttpGet("ventas")]
    public async Task<ActionResult<ApiResponse<ReporteVentaResumenDto>>> GetVentas(
        [FromQuery] DateTime? fechaDesde,
        [FromQuery] DateTime? fechaHasta,
        [FromQuery] int? clienteId,
        [FromQuery] int topProductos,
        CancellationToken cancellationToken)
    {
        var reporte = await _reporteService.GetVentasAsync(
            fechaDesde,
            fechaHasta,
            clienteId,
            topProductos <= 0 ? 10 : topProductos,
            cancellationToken);

        return Ok(ApiResponse<ReporteVentaResumenDto>.Ok(reporte));
    }

    [HttpGet("ventas/pdf")]
    public async Task<IActionResult> ExportVentasPdf(
        [FromQuery] DateTime? fechaDesde,
        [FromQuery] DateTime? fechaHasta,
        [FromQuery] int? clienteId,
        CancellationToken cancellationToken)
    {
        var pdf = await _reporteService.ExportVentasPdfAsync(
            fechaDesde,
            fechaHasta,
            clienteId,
            cancellationToken);

        return File(pdf, "application/pdf", "reporte-ventas.pdf");
    }

    [HttpGet("ventas/excel")]
    public async Task<IActionResult> ExportVentasExcel(
        [FromQuery] DateTime? fechaDesde,
        [FromQuery] DateTime? fechaHasta,
        [FromQuery] int? clienteId,
        CancellationToken cancellationToken)
    {
        var file = await _reporteService.ExportVentasExcelAsync(
            fechaDesde,
            fechaHasta,
            clienteId,
            cancellationToken);

        return File(file, "text/csv; charset=utf-8", "reporte-ventas.csv");
    }
}
