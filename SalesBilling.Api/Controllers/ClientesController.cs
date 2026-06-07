using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.Common.Models;
using SalesBilling.Application.DTOs.Clientes;

namespace SalesBilling.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ClienteDto>>>> GetAll(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var clientes = await _clienteService.GetAllAsync(search, cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<ClienteDto>>.Ok(clientes));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<ClienteDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var cliente = await _clienteService.GetByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<ClienteDto>.Ok(cliente));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ClienteDto>>> Create(
        ClienteCreateDto request,
        CancellationToken cancellationToken)
    {
        var cliente = await _clienteService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = cliente.Id },
            ApiResponse<ClienteDto>.Ok(cliente, "Cliente creado correctamente."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<ClienteDto>>> Update(
        int id,
        ClienteUpdateDto request,
        CancellationToken cancellationToken)
    {
        var cliente = await _clienteService.UpdateAsync(id, request, cancellationToken);

        return Ok(ApiResponse<ClienteDto>.Ok(cliente, "Cliente actualizado correctamente."));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken cancellationToken)
    {
        await _clienteService.DeleteAsync(id, cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { id }, "Cliente eliminado correctamente."));
    }
}
