using SalesBilling.Application.DTOs.Clientes;

namespace SalesBilling.Application.Common.Interfaces;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteDto>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<ClienteDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ClienteDto> CreateAsync(ClienteCreateDto request, CancellationToken cancellationToken = default);
    Task<ClienteDto> UpdateAsync(int id, ClienteUpdateDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
