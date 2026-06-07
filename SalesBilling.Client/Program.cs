using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SalesBilling.Client;
using SalesBilling.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7100/")
});
builder.Services.AddScoped<ApiAuthService>();
builder.Services.AddScoped<ClientesApiService>();
builder.Services.AddScoped<CategoriasApiService>();
builder.Services.AddScoped<ProductosApiService>();
builder.Services.AddScoped<VentasApiService>();
builder.Services.AddScoped<FacturasApiService>();
builder.Services.AddScoped<DashboardApiService>();
builder.Services.AddScoped<ReportesApiService>();
builder.Services.AddScoped<InventarioApiService>();

await builder.Build().RunAsync();
