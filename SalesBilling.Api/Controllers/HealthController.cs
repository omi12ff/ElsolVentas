using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesBilling.Infrastructure.Data;

namespace SalesBilling.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly SalesBillingDbContext _context;

    public HealthController(SalesBillingDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var canConnect = await _context.Database.CanConnectAsync(cancellationToken);

        return Ok(new
        {
            status = "OK",
            database = canConnect ? "Disponible" : "No disponible",
            timestamp = DateTime.UtcNow
        });
    }
}
