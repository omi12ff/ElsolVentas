using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.DTOs.Productos;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Application.Services;

public class ProductoService : IProductoService
{
    private const int LowStockThreshold = 5;
    private readonly IUnitOfWork _unitOfWork;

    public ProductoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ProductoDto>> GetAllAsync(
        string? search = null,
        int? categoriaId = null,
        CancellationToken cancellationToken = default)
    {
        var productos = await _unitOfWork.Productos.GetAllAsync(cancellationToken);
        var categorias = await _unitOfWork.Categorias.GetAllAsync(cancellationToken);
        var categoryNames = categorias.ToDictionary(categoria => categoria.Id, categoria => categoria.Nombre);
        var query = productos.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(producto =>
                Contains(producto.Nombre, term) ||
                Contains(producto.Descripcion, term));
        }

        if (categoriaId is not null && categoriaId > 0)
        {
            query = query.Where(producto => producto.CategoriaId == categoriaId);
        }

        return query
            .OrderBy(producto => producto.Nombre)
            .Select(producto => MapToDto(producto, categoryNames))
            .ToList();
    }

    public async Task<IReadOnlyList<ProductoDto>> GetLowStockAsync(int threshold = LowStockThreshold, CancellationToken cancellationToken = default)
    {
        var safeThreshold = threshold < 0 ? LowStockThreshold : threshold;
        var productos = await GetAllAsync(null, null, cancellationToken);

        return productos
            .Where(producto => producto.Stock <= safeThreshold)
            .OrderBy(producto => producto.Stock)
            .ThenBy(producto => producto.Nombre)
            .ToList();
    }

    public async Task<ProductoDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Producto no encontrado.");

        var categorias = await _unitOfWork.Categorias.GetAllAsync(cancellationToken);
        var categoryNames = categorias.ToDictionary(categoria => categoria.Id, categoria => categoria.Nombre);

        return MapToDto(producto, categoryNames);
    }

    public async Task<ProductoDto> CreateAsync(ProductoCreateDto request, CancellationToken cancellationToken = default)
    {
        ValidatePriceAndStock(request.Precio, request.Stock);
        await EnsureCategoryExistsAsync(request.CategoriaId, cancellationToken);

        var producto = new Producto
        {
            Nombre = NormalizeRequired(request.Nombre),
            Descripcion = NormalizeOptional(request.Descripcion),
            Precio = request.Precio,
            Stock = request.Stock,
            CategoriaId = request.CategoriaId
        };

        await _unitOfWork.Productos.AddAsync(producto, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(producto.Id, cancellationToken);
    }

    public async Task<ProductoDto> UpdateAsync(int id, ProductoUpdateDto request, CancellationToken cancellationToken = default)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Producto no encontrado.");

        ValidatePriceAndStock(request.Precio, request.Stock);
        await EnsureCategoryExistsAsync(request.CategoriaId, cancellationToken);

        producto.Nombre = NormalizeRequired(request.Nombre);
        producto.Descripcion = NormalizeOptional(request.Descripcion);
        producto.Precio = request.Precio;
        producto.Stock = request.Stock;
        producto.CategoriaId = request.CategoriaId;

        _unitOfWork.Productos.Update(producto);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(producto.Id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Producto no encontrado.");

        var hasSales = await _unitOfWork.DetallesVenta.AnyAsync(
            detalle => detalle.ProductoId == id,
            cancellationToken);

        if (hasSales)
        {
            throw new ArgumentException("No se puede eliminar un producto incluido en ventas.");
        }

        _unitOfWork.Productos.Remove(producto);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureCategoryExistsAsync(int categoriaId, CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.Categorias.AnyAsync(
            categoria => categoria.Id == categoriaId,
            cancellationToken);

        if (!exists)
        {
            throw new ArgumentException("La categoria seleccionada no existe.");
        }
    }

    private static void ValidatePriceAndStock(decimal price, int stock)
    {
        if (price <= 0)
        {
            throw new ArgumentException("El precio debe ser mayor a cero.");
        }

        if (stock < 0)
        {
            throw new ArgumentException("El stock no puede ser negativo.");
        }
    }

    private static ProductoDto MapToDto(Producto producto, IReadOnlyDictionary<int, string> categoryNames) =>
        new()
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio,
            Stock = producto.Stock,
            CategoriaId = producto.CategoriaId,
            CategoriaNombre = categoryNames.TryGetValue(producto.CategoriaId, out var name) ? name : "Sin categoria",
            BajoStock = producto.Stock <= LowStockThreshold
        };

    private static string NormalizeRequired(string value) =>
        value.Trim();

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool Contains(string? value, string term) =>
        value?.Contains(term, StringComparison.OrdinalIgnoreCase) == true;
}
