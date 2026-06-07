using System.Net.Http.Json;
using System.Text.Json;
using SalesBilling.Client.Models;

namespace SalesBilling.Client.Services;

public class ProductosApiService
{
    private readonly HttpClient _httpClient;
    private readonly ApiAuthService _authService;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ProductosApiService(HttpClient httpClient, ApiAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<IReadOnlyList<ProductoModel>> GetAllAsync(string? search = null, int? categoriaId = null)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query.Add($"search={Uri.EscapeDataString(search)}");
        }

        if (categoriaId is not null && categoriaId > 0)
        {
            query.Add($"categoriaId={categoriaId}");
        }

        var uri = query.Count == 0
            ? "api/Productos"
            : $"api/Productos?{string.Join("&", query)}";

        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<List<ProductoModel>>(response);

        return apiResponse.Data ?? new List<ProductoModel>();
    }

    public async Task<IReadOnlyList<ProductoModel>> GetLowStockAsync(int threshold = 5)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, $"api/Productos/bajo-stock?threshold={threshold}");
        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<List<ProductoModel>>(response);

        return apiResponse.Data ?? new List<ProductoModel>();
    }

    public async Task<ProductoModel> CreateAsync(ProductoFormModel form)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Post, "api/Productos");
        request.Content = JsonContent.Create(form);

        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<ProductoModel>(response);

        return apiResponse.Data ?? throw new InvalidOperationException("No se recibio el producto creado.");
    }

    public async Task<ProductoModel> UpdateAsync(ProductoFormModel form)
    {
        if (form.Id is null)
        {
            throw new InvalidOperationException("Seleccione un producto para actualizar.");
        }

        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Put, $"api/Productos/{form.Id}");
        request.Content = JsonContent.Create(form);

        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<ProductoModel>(response);

        return apiResponse.Data ?? throw new InvalidOperationException("No se recibio el producto actualizado.");
    }

    public async Task DeleteAsync(int id)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Delete, $"api/Productos/{id}");
        using var response = await _httpClient.SendAsync(request);

        await ReadResponseAsync<object>(response);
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
