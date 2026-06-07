using SalesBilling.Application.DTOs.Facturas;

namespace SalesBilling.Application.Common.Interfaces;

public interface IFacturaService
{
    Task<IReadOnlyList<FacturaDto>> GetAllAsync(
        string? numeroFactura = null,
        int? clienteId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        string? estado = null,
        CancellationToken cancellationToken = default);

    Task<FacturaDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<FacturaDto> UpdateEstadoAsync(
        int id,
        string estado,
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<FacturaDto> AnularAsync(int id, int usuarioId, CancellationToken cancellationToken = default);

    Task<byte[]> GeneratePdfAsync(int id, CancellationToken cancellationToken = default);
}
