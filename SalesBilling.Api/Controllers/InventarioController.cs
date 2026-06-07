using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.Common.Models;
using SalesBilling.Application.DTOs.Inventario;

namespace SalesBilling.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class InventarioController : ControllerBase
{
    private readonly IInventarioService _inventarioService;

    public InventarioController(IInventarioService inventarioService)
    {
        _inventarioService = inventarioService;
    }

    [HttpGet("movimientos")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<MovimientoStockDto>>>> GetMovimientos(
        [FromQuery] int? productoId,
        [FromQuery] DateTime? fechaDesde,
        [FromQuery] DateTime? fechaHasta,
        [FromQuery] string? tipo,
        CancellationToken cancellationToken)
    {
        var movimientos = await _inventarioService.GetMovimientosAsync(
            productoId,
            fechaDesde,
            fechaHasta,
            tipo,
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<MovimientoStockDto>>.Ok(movimientos));
    }

    [HttpPost("entradas")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<ApiResponse<MovimientoStockDto>>> RegistrarEntrada(
        MovimientoStockCreateDto request,
        CancellationToken cancellationToken)
    {
        var movimiento = await _inventarioService.RegistrarEntradaAsync(
            request,
            GetCurrentUserId(),
            cancellationToken);

        return Ok(ApiResponse<MovimientoStockDto>.Ok(movimiento, "Entrada de stock registrada correctamente."));
    }

    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(userId, out var id)
            ? id
            : throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
    }
}
