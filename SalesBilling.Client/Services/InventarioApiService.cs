using System.Net.Http.Json;
using System.Text.Json;
using SalesBilling.Client.Models;

namespace SalesBilling.Client.Services;

public class InventarioApiService
{
    private readonly HttpClient _httpClient;
    private readonly ApiAuthService _authService;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public InventarioApiService(HttpClient httpClient, ApiAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<IReadOnlyList<MovimientoStockModel>> GetMovimientosAsync(
        int? productoId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        string? tipo = null)
    {
        var query = new List<string>();

        if (productoId is not null && productoId > 0)
        {
            query.Add($"productoId={productoId}");
        }

        if (fechaDesde is not null)
        {
            query.Add($"fechaDesde={fechaDesde.Value:yyyy-MM-dd}");
        }

        if (fechaHasta is not null)
        {
            query.Add($"fechaHasta={fechaHasta.Value:yyyy-MM-dd}");
        }

        if (!string.IsNullOrWhiteSpace(tipo))
        {
            query.Add($"tipo={Uri.EscapeDataString(tipo)}");
        }

        var uri = query.Count == 0
            ? "api/Inventario/movimientos"
            : $"api/Inventario/movimientos?{string.Join("&", query)}";

        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<List<MovimientoStockModel>>(response);

        return apiResponse.Data ?? new List<MovimientoStockModel>();
    }

    public async Task<MovimientoStockModel> RegistrarEntradaAsync(MovimientoStockCreateModel form)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Post, "api/Inventario/entradas");
        request.Content = JsonContent.Create(form);

        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<MovimientoStockModel>(response);

        return apiResponse.Data ?? throw new InvalidOperationException("No se recibio el movimiento registrado.");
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
