using System.Text.Json;
using Microsoft.JSInterop;
using SalesBilling.Client.Models;

namespace SalesBilling.Client.Services;

public class ReportesApiService
{
    private readonly HttpClient _httpClient;
    private readonly ApiAuthService _authService;
    private readonly IJSRuntime _jsRuntime;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ReportesApiService(HttpClient httpClient, ApiAuthService authService, IJSRuntime jsRuntime)
    {
        _httpClient = httpClient;
        _authService = authService;
        _jsRuntime = jsRuntime;
    }

    public async Task<ReporteVentaResumenModel> GetVentasAsync(DateTime? fechaDesde, DateTime? fechaHasta, int? clienteId)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, BuildUri("api/Reportes/ventas", fechaDesde, fechaHasta, clienteId));
        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<ReporteVentaResumenModel>(response);

        return apiResponse.Data ?? new ReporteVentaResumenModel();
    }

    public async Task DownloadVentasPdfAsync(DateTime? fechaDesde, DateTime? fechaHasta, int? clienteId)
    {
        await DownloadAsync(BuildUri("api/Reportes/ventas/pdf", fechaDesde, fechaHasta, clienteId), "reporte-ventas.pdf", "application/pdf");
    }

    public async Task DownloadVentasExcelAsync(DateTime? fechaDesde, DateTime? fechaHasta, int? clienteId)
    {
        await DownloadAsync(BuildUri("api/Reportes/ventas/excel", fechaDesde, fechaHasta, clienteId), "reporte-ventas.csv", "text/csv");
    }

    private async Task DownloadAsync(string uri, string fileName, string contentType)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request);
        await _authService.HandleAuthorizationFailureAsync(response);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"No se pudo descargar el reporte. Codigo {(int)response.StatusCode}.");
        }

        var bytes = await response.Content.ReadAsByteArrayAsync();
        await _jsRuntime.InvokeVoidAsync(
            "salesBillingDownloadFile",
            fileName,
            contentType,
            Convert.ToBase64String(bytes));
    }

    private static string BuildUri(string baseUri, DateTime? fechaDesde, DateTime? fechaHasta, int? clienteId)
    {
        var query = new List<string>();

        if (fechaDesde is not null)
        {
            query.Add($"fechaDesde={fechaDesde.Value:yyyy-MM-dd}");
        }

        if (fechaHasta is not null)
        {
            query.Add($"fechaHasta={fechaHasta.Value:yyyy-MM-dd}");
        }

        if (clienteId is not null && clienteId > 0)
        {
            query.Add($"clienteId={clienteId}");
        }

        return query.Count == 0 ? baseUri : $"{baseUri}?{string.Join("&", query)}";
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
