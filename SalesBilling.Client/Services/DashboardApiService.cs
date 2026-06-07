using System.Text.Json;
using SalesBilling.Client.Models;

namespace SalesBilling.Client.Services;

public class DashboardApiService
{
    private readonly HttpClient _httpClient;
    private readonly ApiAuthService _authService;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public DashboardApiService(HttpClient httpClient, ApiAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<DashboardResumenModel> GetResumenAsync(int lowStockThreshold = 5, int latestSalesCount = 5)
    {
        var uri = $"api/Dashboard?lowStockThreshold={lowStockThreshold}&latestSalesCount={latestSalesCount}";

        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<DashboardResumenModel>(response);

        return apiResponse.Data ?? new DashboardResumenModel();
    }

    private async Task<ApiResponse<T>> ReadResponseAsync<T>(HttpResponseMessage response)
    {
        await _authService.HandleAuthorizationFailureAsync(response);

        var content = await response.Content.ReadAsStringAsync();
        var apiResponse = string.IsNullOrWhiteSpace(content)
            ? null
            : JsonSerializer.Deserialize<ApiResponse<T>>(content, _jsonOptions);

        if (!response.IsSuccessStatusCode || apiResponse?.Success != true)
        {
            throw new InvalidOperationException(apiResponse?.Message ?? $"No se pudo completar la solicitud. Codigo {(int)response.StatusCode}.");
        }

        return apiResponse;
    }
}
