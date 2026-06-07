using SalesBilling.Application.DTOs.Categorias;

namespace SalesBilling.Application.Common.Interfaces;

public interface ICategoriaService
{
    Task<IReadOnlyList<CategoriaDto>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<CategoriaDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CategoriaDto> CreateAsync(CategoriaCreateDto request, CancellationToken cancellationToken = default);
    Task<CategoriaDto> UpdateAsync(int id, CategoriaUpdateDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
