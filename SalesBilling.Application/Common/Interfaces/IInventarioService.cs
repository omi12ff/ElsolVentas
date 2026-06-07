using SalesBilling.Application.DTOs.Inventario;

namespace SalesBilling.Application.Common.Interfaces;

public interface IInventarioService
{
    Task<IReadOnlyList<MovimientoStockDto>> GetMovimientosAsync(
        int? productoId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        string? tipo = null,
        CancellationToken cancellationToken = default);

    Task<MovimientoStockDto> RegistrarEntradaAsync(
        MovimientoStockCreateDto request,
        int usuarioId,
        CancellationToken cancellationToken = default);
}
