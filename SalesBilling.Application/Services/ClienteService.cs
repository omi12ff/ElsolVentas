using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.DTOs.Clientes;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IUnitOfWork _unitOfWork;

    public ClienteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ClienteDto>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        var clientes = await _unitOfWork.Clientes.GetAllAsync(cancellationToken);
        var query = clientes.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(cliente =>
                Contains(cliente.Nombre, term) ||
                Contains(cliente.Documento, term) ||
                Contains(cliente.Email, term));
        }

        return query
            .OrderBy(cliente => cliente.Nombre)
            .Select(MapToDto)
            .ToList();
    }

    public async Task<ClienteDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Cliente no encontrado.");

        return MapToDto(cliente);
    }

    public async Task<ClienteDto> CreateAsync(ClienteCreateDto request, CancellationToken cancellationToken = default)
    {
        var documento = NormalizeRequired(request.Documento);
        var email = NormalizeOptionalEmail(request.Email);

        await EnsureDocumentIsAvailableAsync(documento, null, cancellationToken);
        await EnsureEmailIsAvailableAsync(email, null, cancellationToken);

        var cliente = new Cliente
        {
            Nombre = NormalizeRequired(request.Nombre),
            Documento = documento,
            Telefono = NormalizeOptional(request.Telefono),
            Email = email,
            Direccion = NormalizeOptional(request.Direccion)
        };

        await _unitOfWork.Clientes.AddAsync(cliente, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(cliente);
    }

    public async Task<ClienteDto> UpdateAsync(int id, ClienteUpdateDto request, CancellationToken cancellationToken = default)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Cliente no encontrado.");

        var documento = NormalizeRequired(request.Documento);
        var email = NormalizeOptionalEmail(request.Email);

        await EnsureDocumentIsAvailableAsync(documento, id, cancellationToken);
        await EnsureEmailIsAvailableAsync(email, id, cancellationToken);

        cliente.Nombre = NormalizeRequired(request.Nombre);
        cliente.Documento = documento;
        cliente.Telefono = NormalizeOptional(request.Telefono);
        cliente.Email = email;
        cliente.Direccion = NormalizeOptional(request.Direccion);

        _unitOfWork.Clientes.Update(cliente);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(cliente);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Cliente no encontrado.");

        var hasSales = await _unitOfWork.Ventas.AnyAsync(venta => venta.ClienteId == id, cancellationToken);
        if (hasSales)
        {
            throw new ArgumentException("No se puede eliminar un cliente con ventas registradas.");
        }

        _unitOfWork.Clientes.Remove(cliente);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureDocumentIsAvailableAsync(string documento, int? currentClientId, CancellationToken cancellationToken)
    {
        var exists = currentClientId is null
            ? await _unitOfWork.Clientes.AnyAsync(cliente => cliente.Documento == documento, cancellationToken)
            : await _unitOfWork.Clientes.AnyAsync(cliente => cliente.Documento == documento && cliente.Id != currentClientId, cancellationToken);

        if (exists)
        {
            throw new ArgumentException("Ya existe un cliente con ese documento.");
        }
    }

    private async Task EnsureEmailIsAvailableAsync(string? email, int? currentClientId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        var exists = currentClientId is null
            ? await _unitOfWork.Clientes.AnyAsync(cliente => cliente.Email == email, cancellationToken)
            : await _unitOfWork.Clientes.AnyAsync(cliente => cliente.Email == email && cliente.Id != currentClientId, cancellationToken);

        if (exists)
        {
            throw new ArgumentException("Ya existe un cliente con ese email.");
        }
    }

    private static ClienteDto MapToDto(Cliente cliente) =>
        new()
        {
            Id = cliente.Id,
            Nombre = cliente.Nombre,
            Documento = cliente.Documento,
            Telefono = cliente.Telefono,
            Email = cliente.Email,
            Direccion = cliente.Direccion
        };

    private static string NormalizeRequired(string value) =>
        value.Trim();

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? NormalizeOptionalEmail(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToLowerInvariant();

    private static bool Contains(string? value, string term) =>
        value?.Contains(term, StringComparison.OrdinalIgnoreCase) == true;
}
