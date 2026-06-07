using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.Common.Models;
using SalesBilling.Application.DTOs.Facturas;

namespace SalesBilling.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class FacturasController : ControllerBase
{
    private readonly IFacturaService _facturaService;

    public FacturasController(IFacturaService facturaService)
    {
        _facturaService = facturaService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<FacturaDto>>>> GetAll(
        [FromQuery] string? numeroFactura,
        [FromQuery] int? clienteId,
        [FromQuery] DateTime? fechaDesde,
        [FromQuery] DateTime? fechaHasta,
        [FromQuery] string? estado,
        CancellationToken cancellationToken)
    {
        var facturas = await _facturaService.GetAllAsync(
            numeroFactura,
            clienteId,
            fechaDesde,
            fechaHasta,
            estado,
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<FacturaDto>>.Ok(facturas));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<FacturaDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var factura = await _facturaService.GetByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<FacturaDto>.Ok(factura));
    }

    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> DownloadPdf(int id, CancellationToken cancellationToken)
    {
        var factura = await _facturaService.GetByIdAsync(id, cancellationToken);
        var pdf = await _facturaService.GeneratePdfAsync(id, cancellationToken);
        var fileName = $"factura-{SanitizeFileName(factura.NumeroFactura)}.pdf";

        return File(pdf, "application/pdf", fileName);
    }

    [HttpPut("{id:int}/estado")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<ApiResponse<FacturaDto>>> UpdateEstado(
        int id,
        FacturaEstadoUpdateDto request,
        CancellationToken cancellationToken)
    {
        var factura = await _facturaService.UpdateEstadoAsync(
            id,
            request.Estado,
            GetCurrentUserId(),
            cancellationToken);

        return Ok(ApiResponse<FacturaDto>.Ok(factura, "Estado de factura actualizado correctamente."));
    }

    [HttpPost("{id:int}/anular")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<ApiResponse<FacturaDto>>> Anular(int id, CancellationToken cancellationToken)
    {
        var factura = await _facturaService.AnularAsync(id, GetCurrentUserId(), cancellationToken);

        return Ok(ApiResponse<FacturaDto>.Ok(factura, "Factura anulada correctamente."));
    }

    private static string SanitizeFileName(string value)
    {
        var invalidChars = Path.GetInvalidFileNameChars();

        return string.Concat(value.Select(character =>
            invalidChars.Contains(character) ? '-' : character));
    }

    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(userId, out var id)
            ? id
            : throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
    }
}
