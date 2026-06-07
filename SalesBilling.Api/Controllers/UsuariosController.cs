using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.Common.Models;
using SalesBilling.Application.DTOs.Usuarios;

namespace SalesBilling.Api.Controllers;

[ApiController]
[Authorize(Roles = "Administrador")]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UsuarioDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var usuarios = await _usuarioService.GetAllAsync(cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<UsuarioDto>>.Ok(usuarios));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<UsuarioDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioService.GetByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<UsuarioDto>.Ok(usuario));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<UsuarioDto>>> Create(
        UsuarioCreateDto request,
        CancellationToken cancellationToken)
    {
        var usuario = await _usuarioService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = usuario.Id },
            ApiResponse<UsuarioDto>.Ok(usuario, "Usuario creado correctamente."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<UsuarioDto>>> Update(
        int id,
        UsuarioUpdateDto request,
        CancellationToken cancellationToken)
    {
        var usuario = await _usuarioService.UpdateAsync(id, request, cancellationToken);

        return Ok(ApiResponse<UsuarioDto>.Ok(usuario, "Usuario actualizado correctamente."));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken cancellationToken)
    {
        await _usuarioService.DeleteAsync(id, cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { id }, "Usuario eliminado correctamente."));
    }
}
