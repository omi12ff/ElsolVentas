using System.Text.Json;
using System.Net.Http.Json;
using Microsoft.JSInterop;
using SalesBilling.Client.Models;

namespace SalesBilling.Client.Services;

public class FacturasApiService
{
    private readonly HttpClient _httpClient;
    private readonly ApiAuthService _authService;
    private readonly IJSRuntime _jsRuntime;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public FacturasApiService(HttpClient httpClient, ApiAuthService authService, IJSRuntime jsRuntime)
    {
        _httpClient = httpClient;
        _authService = authService;
        _jsRuntime = jsRuntime;
    }

    public async Task<IReadOnlyList<FacturaModel>> GetAllAsync(
        string? numeroFactura = null,
        int? clienteId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        string? estado = null)
    {
        var query = new List<string>();

        if (!string.IsNullOrWhiteSpace(numeroFactura))
        {
            query.Add($"numeroFactura={Uri.EscapeDataString(numeroFactura)}");
        }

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

        if (!string.IsNullOrWhiteSpace(estado))
        {
            query.Add($"estado={Uri.EscapeDataString(estado)}");
        }

        var uri = query.Count == 0
            ? "api/Facturas"
            : $"api/Facturas?{string.Join("&", query)}";

        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<List<FacturaModel>>(response);

        return apiResponse.Data ?? new List<FacturaModel>();
    }

    public async Task<FacturaModel> GetByIdAsync(int id)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, $"api/Facturas/{id}");
        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<FacturaModel>(response);

        return apiResponse.Data ?? throw new InvalidOperationException("No se recibio la factura.");
    }

    public async Task DownloadPdfAsync(int id, string numeroFactura)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, $"api/Facturas/{id}/pdf");
        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorMessageAsync(response));
        }

        var pdfBytes = await response.Content.ReadAsByteArrayAsync();
        var fileName = $"factura-{SanitizeFileName(numeroFactura)}.pdf";

        await _jsRuntime.InvokeVoidAsync(
            "salesBillingDownloadFile",
            fileName,
            "application/pdf",
            Convert.ToBase64String(pdfBytes));
    }

    public async Task<FacturaModel> UpdateEstadoAsync(int id, string estado)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Put, $"api/Facturas/{id}/estado");
        request.Content = JsonContent.Create(new { estado });

        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<FacturaModel>(response);

        return apiResponse.Data ?? throw new InvalidOperationException("No se recibio la factura actualizada.");
    }

    public async Task<FacturaModel> AnularAsync(int id)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Post, $"api/Facturas/{id}/anular");
        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<FacturaModel>(response);

        return apiResponse.Data ?? throw new InvalidOperationException("No se recibio la factura anulada.");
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

    private async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
    {
        await _authService.HandleAuthorizationFailureAsync(response);

        var content = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(content))
        {
            return $"No se pudo descargar el PDF. Codigo {(int)response.StatusCode}.";
        }

        try
        {
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<object>>(content, _jsonOptions);
            return apiResponse?.Message ?? content;
        }
        catch (JsonException)
        {
            return content;
        }
    }

    private static string SanitizeFileName(string value)
    {
        var invalidChars = Path.GetInvalidFileNameChars();

        return string.Concat(value.Select(character =>
            invalidChars.Contains(character) ? '-' : character));
    }
}
