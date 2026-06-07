using SalesBilling.Application.DTOs.Productos;

namespace SalesBilling.Application.Common.Interfaces;

public interface IProductoService
{
    Task<IReadOnlyList<ProductoDto>> GetAllAsync(
        string? search = null,
        int? categoriaId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductoDto>> GetLowStockAsync(int threshold = 5, CancellationToken cancellationToken = default);
    Task<ProductoDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductoDto> CreateAsync(ProductoCreateDto request, CancellationToken cancellationToken = default);
    Task<ProductoDto> UpdateAsync(int id, ProductoUpdateDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
