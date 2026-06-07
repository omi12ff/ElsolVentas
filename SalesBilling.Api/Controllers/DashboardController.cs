using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.Common.Models;
using SalesBilling.Application.DTOs.Dashboard;

namespace SalesBilling.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<DashboardResumenDto>>> GetResumen(
        [FromQuery] int lowStockThreshold,
        [FromQuery] int latestSalesCount,
        CancellationToken cancellationToken)
    {
        var resumen = await _dashboardService.GetResumenAsync(
            lowStockThreshold <= 0 ? 5 : lowStockThreshold,
            latestSalesCount <= 0 ? 5 : latestSalesCount,
            cancellationToken);

        return Ok(ApiResponse<DashboardResumenDto>.Ok(resumen));
    }
}
