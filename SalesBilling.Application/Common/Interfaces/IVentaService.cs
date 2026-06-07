using SalesBilling.Application.DTOs.Ventas;

namespace SalesBilling.Application.Common.Interfaces;

public interface IVentaService
{
    Task<IReadOnlyList<VentaDto>> GetAllAsync(
        int? clienteId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        string? numeroFactura = null,
        CancellationToken cancellationToken = default);

    Task<VentaDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<VentaDto> CreateAsync(VentaCreateDto request, int usuarioId, CancellationToken cancellationToken = default);
}
