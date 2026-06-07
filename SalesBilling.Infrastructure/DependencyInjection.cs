using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.Services;
using SalesBilling.Infrastructure.Data;
using SalesBilling.Infrastructure.Repositories;
using SalesBilling.Infrastructure.Security;

namespace SalesBilling.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontro la cadena de conexion 'DefaultConnection'.");

        services.AddDbContext<SalesBillingDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IProductoService, ProductoService>();
        services.AddScoped<IVentaService, VentaService>();
        services.AddScoped<IFacturaService, FacturaService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IInventarioService, InventarioService>();
        services.AddScoped<IReporteService, ReporteService>();

        return services;
    }
}
