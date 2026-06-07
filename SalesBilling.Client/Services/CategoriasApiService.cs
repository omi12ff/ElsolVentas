using System.Net.Http.Json;
using System.Text.Json;
using SalesBilling.Client.Models;

namespace SalesBilling.Client.Services;

public class CategoriasApiService
{
    private readonly HttpClient _httpClient;
    private readonly ApiAuthService _authService;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public CategoriasApiService(HttpClient httpClient, ApiAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<IReadOnlyList<CategoriaModel>> GetAllAsync(string? search = null)
    {
        var uri = string.IsNullOrWhiteSpace(search)
            ? "api/Categorias"
            : $"api/Categorias?search={Uri.EscapeDataString(search)}";

        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<List<CategoriaModel>>(response);

        return apiResponse.Data ?? new List<CategoriaModel>();
    }

    public async Task<CategoriaModel> CreateAsync(CategoriaFormModel form)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Post, "api/Categorias");
        request.Content = JsonContent.Create(form);

        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<CategoriaModel>(response);

        return apiResponse.Data ?? throw new InvalidOperationException("No se recibio la categoria creada.");
    }

    public async Task<CategoriaModel> UpdateAsync(CategoriaFormModel form)
    {
        if (form.Id is null)
        {
            throw new InvalidOperationException("Seleccione una categoria para actualizar.");
        }

        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Put, $"api/Categorias/{form.Id}");
        request.Content = JsonContent.Create(form);

        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<CategoriaModel>(response);

        return apiResponse.Data ?? throw new InvalidOperationException("No se recibio la categoria actualizada.");
    }

    public async Task DeleteAsync(int id)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Delete, $"api/Categorias/{id}");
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
