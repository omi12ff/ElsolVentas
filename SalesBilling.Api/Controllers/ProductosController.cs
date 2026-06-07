using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.Common.Models;
using SalesBilling.Application.DTOs.Productos;

namespace SalesBilling.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _productoService;

    public ProductosController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProductoDto>>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? categoriaId,
        CancellationToken cancellationToken)
    {
        var productos = await _productoService.GetAllAsync(search, categoriaId, cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<ProductoDto>>.Ok(productos));
    }

    [HttpGet("bajo-stock")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProductoDto>>>> GetLowStock(
        [FromQuery] int threshold,
        CancellationToken cancellationToken)
    {
        var productos = await _productoService.GetLowStockAsync(threshold <= 0 ? 5 : threshold, cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<ProductoDto>>.Ok(productos));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<ProductoDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var producto = await _productoService.GetByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<ProductoDto>.Ok(producto));
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<ApiResponse<ProductoDto>>> Create(
        ProductoCreateDto request,
        CancellationToken cancellationToken)
    {
        var producto = await _productoService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = producto.Id },
            ApiResponse<ProductoDto>.Ok(producto, "Producto creado correctamente."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<ApiResponse<ProductoDto>>> Update(
        int id,
        ProductoUpdateDto request,
        CancellationToken cancellationToken)
    {
        var producto = await _productoService.UpdateAsync(id, request, cancellationToken);

        return Ok(ApiResponse<ProductoDto>.Ok(producto, "Producto actualizado correctamente."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken cancellationToken)
    {
        await _productoService.DeleteAsync(id, cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { id }, "Producto eliminado correctamente."));
    }
}
