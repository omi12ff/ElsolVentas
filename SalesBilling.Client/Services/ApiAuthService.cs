using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SalesBilling.Client.Models;

namespace SalesBilling.Client.Services;

public class ApiAuthService
{
    private const string TokenKey = "salesbilling_token";
    private const string UserKey = "salesbilling_user";
    private readonly HttpClient _httpClient;
    private readonly IJSRuntime _jsRuntime;
    private readonly NavigationManager _navigation;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    private bool _initialized;

    public ApiAuthService(HttpClient httpClient, IJSRuntime jsRuntime, NavigationManager navigation)
    {
        _httpClient = httpClient;
        _jsRuntime = jsRuntime;
        _navigation = navigation;
    }

    public string? Token { get; private set; }
    public UserSession? User { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(Token);
    public bool IsAdmin => string.Equals(User?.Rol, "Administrador", StringComparison.OrdinalIgnoreCase);
    public bool IsVendedor => string.Equals(User?.Rol, "Vendedor", StringComparison.OrdinalIgnoreCase);
    public event Action? AuthenticationStateChanged;

    public async Task InitializeAsync()
    {
        if (_initialized)
        {
            return;
        }

        Token = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", TokenKey);
        var userJson = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", UserKey);
        User = string.IsNullOrWhiteSpace(userJson)
            ? null
            : JsonSerializer.Deserialize<UserSession>(userJson, _jsonOptions);

        _initialized = true;
    }

    public async Task LoginAsync(LoginRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/Auth/login", request);
        var apiResponse = await ReadResponseAsync<AuthResponse>(response);

        if (apiResponse.Data is null)
        {
            throw new InvalidOperationException("No se recibio informacion de autenticacion.");
        }

        Token = apiResponse.Data.Token;
        User = apiResponse.Data.Usuario;

        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, Token);
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", UserKey, JsonSerializer.Serialize(User));
        _initialized = true;
        AuthenticationStateChanged?.Invoke();
    }

    public async Task LogoutAsync()
    {
        Token = null;
        User = null;

        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", UserKey);
        AuthenticationStateChanged?.Invoke();
    }

    public async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(HttpMethod method, string requestUri)
    {
        await InitializeAsync();

        var request = new HttpRequestMessage(method, requestUri);
        if (!string.IsNullOrWhiteSpace(Token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
        }

        return request;
    }

    public async Task HandleAuthorizationFailureAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await LogoutAsync();
            var current = _navigation.ToBaseRelativePath(_navigation.Uri);
            var returnUrl = string.IsNullOrWhiteSpace(current) ? string.Empty : $"?returnUrl={Uri.EscapeDataString(current)}";
            _navigation.NavigateTo($"/login{returnUrl}");
            throw new InvalidOperationException("Tu sesion expiro o no es valida. Inicia sesion nuevamente.");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            throw new InvalidOperationException("No tienes permisos para realizar esta accion.");
        }
    }

    private async Task<ApiResponse<T>> ReadResponseAsync<T>(HttpResponseMessage response)
    {
        await HandleAuthorizationFailureAsync(response);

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
