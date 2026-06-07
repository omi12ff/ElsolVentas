using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.DTOs.Inventario;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Application.Services;

public class InventarioService : IInventarioService
{
    private readonly IUnitOfWork _unitOfWork;

    public InventarioService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<MovimientoStockDto>> GetMovimientosAsync(
        int? productoId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        string? tipo = null,
        CancellationToken cancellationToken = default)
    {
        var movimientos = await _unitOfWork.MovimientosStock.GetAllAsync(cancellationToken);
        var query = movimientos.AsEnumerable();

        if (productoId is not null && productoId > 0)
        {
            query = query.Where(movimiento => movimiento.ProductoId == productoId);
        }

        if (fechaDesde is not null)
        {
            query = query.Where(movimiento => movimiento.Fecha.Date >= fechaDesde.Value.Date);
        }

        if (fechaHasta is not null)
        {
            query = query.Where(movimiento => movimiento.Fecha.Date <= fechaHasta.Value.Date);
        }

        if (!string.IsNullOrWhiteSpace(tipo))
        {
            query = query.Where(movimiento => string.Equals(movimiento.Tipo, tipo.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        return await MapMovimientosAsync(
            query.OrderByDescending(movimiento => movimiento.Fecha).ToList(),
            cancellationToken);
    }

    public async Task<MovimientoStockDto> RegistrarEntradaAsync(
        MovimientoStockCreateDto request,
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        if (request.Cantidad <= 0)
        {
            throw new ArgumentException("La cantidad debe ser mayor a cero.");
        }

        var producto = await _unitOfWork.Productos.GetByIdAsync(request.ProductoId, cancellationToken)
            ?? throw new KeyNotFoundException("Producto no encontrado.");

        var previousStock = producto.Stock;
        producto.Stock += request.Cantidad;

        var movimiento = new MovimientoStock
        {
            ProductoId = producto.Id,
            UsuarioId = usuarioId,
            Fecha = DateTime.UtcNow,
            Tipo = "Entrada",
            Cantidad = request.Cantidad,
            StockAnterior = previousStock,
            StockNuevo = producto.Stock,
            Motivo = NormalizeRequired(request.Motivo),
            Referencia = NormalizeOptional(request.Referencia)
        };

        _unitOfWork.Productos.Update(producto);
        await _unitOfWork.MovimientosStock.AddAsync(movimiento, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return (await MapMovimientosAsync(new[] { movimiento }, cancellationToken)).Single();
    }

    private async Task<List<MovimientoStockDto>> MapMovimientosAsync(
        IEnumerable<MovimientoStock> movimientos,
        CancellationToken cancellationToken)
    {
        var movimientosList = movimientos.ToList();
        var productos = (await _unitOfWork.Productos.GetAllAsync(cancellationToken))
            .ToDictionary(producto => producto.Id, producto => producto.Nombre);
        var usuarios = (await _unitOfWork.Usuarios.GetAllAsync(cancellationToken))
            .ToDictionary(usuario => usuario.Id, usuario => usuario.Nombre);

        return movimientosList
            .Select(movimiento => new MovimientoStockDto
            {
                Id = movimiento.Id,
                ProductoId = movimiento.ProductoId,
                ProductoNombre = productos.TryGetValue(movimiento.ProductoId, out var productoNombre)
                    ? productoNombre
                    : "Producto no encontrado",
                UsuarioId = movimiento.UsuarioId,
                UsuarioNombre = movimiento.UsuarioId is not null && usuarios.TryGetValue(movimiento.UsuarioId.Value, out var usuarioNombre)
                    ? usuarioNombre
                    : "Sistema",
                Fecha = movimiento.Fecha,
                Tipo = movimiento.Tipo,
                Cantidad = movimiento.Cantidad,
                StockAnterior = movimiento.StockAnterior,
                StockNuevo = movimiento.StockNuevo,
                Motivo = movimiento.Motivo,
                Referencia = movimiento.Referencia
            })
            .ToList();
    }

    private static string NormalizeRequired(string value) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("El motivo es obligatorio.")
            : value.Trim();

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
