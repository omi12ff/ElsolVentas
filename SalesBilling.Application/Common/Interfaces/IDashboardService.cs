using SalesBilling.Application.DTOs.Dashboard;

namespace SalesBilling.Application.Common.Interfaces;

public interface IDashboardService
{
    Task<DashboardResumenDto> GetResumenAsync(
        int lowStockThreshold = 5,
        int latestSalesCount = 5,
        CancellationToken cancellationToken = default);
}
