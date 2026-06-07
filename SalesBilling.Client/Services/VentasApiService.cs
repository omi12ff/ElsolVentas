using System.Net.Http.Json;
using System.Text.Json;
using SalesBilling.Client.Models;

namespace SalesBilling.Client.Services;

public class VentasApiService
{
    private readonly HttpClient _httpClient;
    private readonly ApiAuthService _authService;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public VentasApiService(HttpClient httpClient, ApiAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<IReadOnlyList<VentaModel>> GetAllAsync(
        int? clienteId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        string? numeroFactura = null)
    {
        var query = new List<string>();

        if (clienteId is not null && clienteId > 0)
        {
            query.Add($"clienteId={clienteId}");
        }

        if (fechaDesde is not null)
        {
            query.Add($"fechaDesde={fechaDesde.Value:yyyy-MM-dd}");
        }

        if (fechaHasta is not null)
        {
            query.Add($"fechaHasta={fechaHasta.Value:yyyy-MM-dd}");
        }

        if (!string.IsNullOrWhiteSpace(numeroFactura))
        {
            query.Add($"numeroFactura={Uri.EscapeDataString(numeroFactura)}");
        }

        var uri = query.Count == 0
            ? "api/Ventas"
            : $"api/Ventas?{string.Join("&", query)}";

        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<List<VentaModel>>(response);

        return apiResponse.Data ?? new List<VentaModel>();
    }

    public async Task<VentaModel> CreateAsync(VentaCreateModel form)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Post, "api/Ventas");
        request.Content = JsonContent.Create(form);

        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<VentaModel>(response);

        return apiResponse.Data ?? throw new InvalidOperationException("No se recibio la venta registrada.");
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
