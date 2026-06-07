using SalesBilling.Application.DTOs.Usuarios;

namespace SalesBilling.Application.Common.Interfaces;

public interface IUsuarioService
{
    Task<IReadOnlyList<UsuarioDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UsuarioDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<UsuarioDto> CreateAsync(UsuarioCreateDto request, CancellationToken cancellationToken = default);
    Task<UsuarioDto> UpdateAsync(int id, UsuarioUpdateDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
