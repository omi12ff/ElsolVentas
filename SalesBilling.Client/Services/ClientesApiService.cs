using System.Net.Http.Json;
using System.Text.Json;
using SalesBilling.Client.Models;

namespace SalesBilling.Client.Services;

public class ClientesApiService
{
    private readonly HttpClient _httpClient;
    private readonly ApiAuthService _authService;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ClientesApiService(HttpClient httpClient, ApiAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<IReadOnlyList<ClienteModel>> GetAllAsync(string? search = null)
    {
        var uri = string.IsNullOrWhiteSpace(search)
            ? "api/Clientes"
            : $"api/Clientes?search={Uri.EscapeDataString(search)}";

        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<List<ClienteModel>>(response);

        return apiResponse.Data ?? new List<ClienteModel>();
    }

    public async Task<ClienteModel> CreateAsync(ClienteFormModel form)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Post, "api/Clientes");
        request.Content = JsonContent.Create(form);

        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<ClienteModel>(response);

        return apiResponse.Data ?? throw new InvalidOperationException("No se recibio el cliente creado.");
    }

    public async Task<ClienteModel> UpdateAsync(ClienteFormModel form)
    {
        if (form.Id is null)
        {
            throw new InvalidOperationException("Seleccione un cliente para actualizar.");
        }

        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Put, $"api/Clientes/{form.Id}");
        request.Content = JsonContent.Create(form);

        using var response = await _httpClient.SendAsync(request);
        var apiResponse = await ReadResponseAsync<ClienteModel>(response);

        return apiResponse.Data ?? throw new InvalidOperationException("No se recibio el cliente actualizado.");
    }

    public async Task DeleteAsync(int id)
    {
        using var request = await _authService.CreateAuthorizedRequestAsync(HttpMethod.Delete, $"api/Clientes/{id}");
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
