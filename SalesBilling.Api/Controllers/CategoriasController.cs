using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.Common.Models;
using SalesBilling.Application.DTOs.Categorias;

namespace SalesBilling.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoriaDto>>>> GetAll(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var categorias = await _categoriaService.GetAllAsync(search, cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<CategoriaDto>>.Ok(categorias));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<CategoriaDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var categoria = await _categoriaService.GetByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<CategoriaDto>.Ok(categoria));
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<ApiResponse<CategoriaDto>>> Create(
        CategoriaCreateDto request,
        CancellationToken cancellationToken)
    {
        var categoria = await _categoriaService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = categoria.Id },
            ApiResponse<CategoriaDto>.Ok(categoria, "Categoria creada correctamente."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<ApiResponse<CategoriaDto>>> Update(
        int id,
        CategoriaUpdateDto request,
        CancellationToken cancellationToken)
    {
        var categoria = await _categoriaService.UpdateAsync(id, request, cancellationToken);

        return Ok(ApiResponse<CategoriaDto>.Ok(categoria, "Categoria actualizada correctamente."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken cancellationToken)
    {
        await _categoriaService.DeleteAsync(id, cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { id }, "Categoria eliminada correctamente."));
    }
}
