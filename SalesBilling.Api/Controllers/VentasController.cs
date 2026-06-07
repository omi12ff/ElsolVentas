using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.Common.Models;
using SalesBilling.Application.DTOs.Ventas;

namespace SalesBilling.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class VentasController : ControllerBase
{
    private readonly IVentaService _ventaService;

    public VentasController(IVentaService ventaService)
    {
        _ventaService = ventaService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<VentaDto>>>> GetAll(
        [FromQuery] int? clienteId,
        [FromQuery] DateTime? fechaDesde,
        [FromQuery] DateTime? fechaHasta,
        [FromQuery] string? numeroFactura,
        CancellationToken cancellationToken)
    {
        var ventas = await _ventaService.GetAllAsync(
            clienteId,
            fechaDesde,
            fechaHasta,
            numeroFactura,
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<VentaDto>>.Ok(ventas));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<VentaDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var venta = await _ventaService.GetByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<VentaDto>.Ok(venta));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<VentaDto>>> Create(
        VentaCreateDto request,
        CancellationToken cancellationToken)
    {
        var usuarioId = GetCurrentUserId();
        var venta = await _ventaService.CreateAsync(request, usuarioId, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = venta.Id },
            ApiResponse<VentaDto>.Ok(venta, "Venta registrada correctamente."));
    }

    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(userId, out var id)
            ? id
            : throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
    }
}
