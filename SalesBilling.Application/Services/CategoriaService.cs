using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.DTOs.Categorias;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CategoriaDto>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        var categorias = await _unitOfWork.Categorias.GetAllAsync(cancellationToken);
        var productos = await _unitOfWork.Productos.GetAllAsync(cancellationToken);
        var query = categorias.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(categoria => Contains(categoria.Nombre, term));
        }

        var productCounts = productos
            .GroupBy(producto => producto.CategoriaId)
            .ToDictionary(group => group.Key, group => group.Count());

        return query
            .OrderBy(categoria => categoria.Nombre)
            .Select(categoria => MapToDto(categoria, productCounts))
            .ToList();
    }

    public async Task<CategoriaDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Categoria no encontrada.");

        var productCount = (await _unitOfWork.Productos.FindAsync(
            producto => producto.CategoriaId == id,
            cancellationToken)).Count;

        return MapToDto(categoria, productCount);
    }

    public async Task<CategoriaDto> CreateAsync(CategoriaCreateDto request, CancellationToken cancellationToken = default)
    {
        var nombre = NormalizeRequired(request.Nombre);
        await EnsureNameIsAvailableAsync(nombre, null, cancellationToken);

        var categoria = new Categoria { Nombre = nombre };

        await _unitOfWork.Categorias.AddAsync(categoria, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(categoria, 0);
    }

    public async Task<CategoriaDto> UpdateAsync(int id, CategoriaUpdateDto request, CancellationToken cancellationToken = default)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Categoria no encontrada.");

        var nombre = NormalizeRequired(request.Nombre);
        await EnsureNameIsAvailableAsync(nombre, id, cancellationToken);

        categoria.Nombre = nombre;
        _unitOfWork.Categorias.Update(categoria);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var productCount = (await _unitOfWork.Productos.FindAsync(
            producto => producto.CategoriaId == id,
            cancellationToken)).Count;

        return MapToDto(categoria, productCount);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Categoria no encontrada.");

        var hasProducts = await _unitOfWork.Productos.AnyAsync(
            producto => producto.CategoriaId == id,
            cancellationToken);

        if (hasProducts)
        {
            throw new ArgumentException("No se puede eliminar una categoria con productos registrados.");
        }

        _unitOfWork.Categorias.Remove(categoria);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureNameIsAvailableAsync(string nombre, int? currentCategoryId, CancellationToken cancellationToken)
    {
        var exists = currentCategoryId is null
            ? await _unitOfWork.Categorias.AnyAsync(categoria => categoria.Nombre == nombre, cancellationToken)
            : await _unitOfWork.Categorias.AnyAsync(categoria => categoria.Nombre == nombre && categoria.Id != currentCategoryId, cancellationToken);

        if (exists)
        {
            throw new ArgumentException("Ya existe una categoria con ese nombre.");
        }
    }

    private static CategoriaDto MapToDto(Categoria categoria, IReadOnlyDictionary<int, int> productCounts) =>
        MapToDto(categoria, productCounts.TryGetValue(categoria.Id, out var count) ? count : 0);

    private static CategoriaDto MapToDto(Categoria categoria, int productCount) =>
        new()
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            ProductosCount = productCount
        };

    private static string NormalizeRequired(string value) =>
        value.Trim();

    private static bool Contains(string? value, string term) =>
        value?.Contains(term, StringComparison.OrdinalIgnoreCase) == true;
}
