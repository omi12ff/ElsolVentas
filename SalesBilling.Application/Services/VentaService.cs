using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.DTOs.Ventas;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Application.Services;

public class VentaService : IVentaService
{
    private const decimal IvaRate = 0.10m;
    private readonly IUnitOfWork _unitOfWork;

    public VentaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<VentaDto>> GetAllAsync(
        int? clienteId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        string? numeroFactura = null,
        CancellationToken cancellationToken = default)
    {
        var ventas = await _unitOfWork.Ventas.GetAllAsync(cancellationToken);
        var facturas = await _unitOfWork.Facturas.GetAllAsync(cancellationToken);
        var query = ventas.AsEnumerable();

        if (clienteId is not null && clienteId > 0)
        {
            query = query.Where(venta => venta.ClienteId == clienteId);
        }

        if (fechaDesde is not null)
        {
            query = query.Where(venta => venta.Fecha.Date >= fechaDesde.Value.Date);
        }

        if (fechaHasta is not null)
        {
            query = query.Where(venta => venta.Fecha.Date <= fechaHasta.Value.Date);
        }

        if (!string.IsNullOrWhiteSpace(numeroFactura))
        {
            var term = numeroFactura.Trim();
            var matchingSaleIds = facturas
                .Where(factura => factura.NumeroFactura.Contains(term, StringComparison.OrdinalIgnoreCase))
                .Select(factura => factura.VentaId)
                .ToHashSet();

            query = query.Where(venta => matchingSaleIds.Contains(venta.Id));
        }

        return await MapVentasAsync(
            query.OrderByDescending(venta => venta.Fecha).ToList(),
            cancellationToken);
    }

    public async Task<VentaDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var venta = await _unitOfWork.Ventas.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Venta no encontrada.");

        return (await MapVentasAsync(new[] { venta }, cancellationToken)).Single();
    }

    public async Task<VentaDto> CreateAsync(VentaCreateDto request, int usuarioId, CancellationToken cancellationToken = default)
    {
        if (request.Detalles.Count == 0)
        {
            throw new ArgumentException("Debe agregar al menos un producto a la venta.");
        }

        if (request.Descuento < 0)
        {
            throw new ArgumentException("El descuento no puede ser negativo.");
        }

        var clienteExists = await _unitOfWork.Clientes.AnyAsync(cliente => cliente.Id == request.ClienteId, cancellationToken);
        if (!clienteExists)
        {
            throw new ArgumentException("El cliente seleccionado no existe.");
        }

        var usuarioExists = await _unitOfWork.Usuarios.AnyAsync(usuario => usuario.Id == usuarioId, cancellationToken);
        if (!usuarioExists)
        {
            throw new ArgumentException("El usuario autenticado no existe.");
        }

        var groupedDetails = request.Detalles
            .GroupBy(detalle => detalle.ProductoId)
            .Select(group => new
            {
                ProductoId = group.Key,
                Cantidad = group.Sum(detalle => detalle.Cantidad)
            })
            .ToList();

        if (groupedDetails.Any(detalle => detalle.ProductoId <= 0 || detalle.Cantidad <= 0))
        {
            throw new ArgumentException("Todos los productos deben tener una cantidad mayor a cero.");
        }

        var productos = new Dictionary<int, Producto>();
        foreach (var detail in groupedDetails)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(detail.ProductoId, cancellationToken)
                ?? throw new ArgumentException($"Producto no encontrado: {detail.ProductoId}.");

            if (producto.Stock < detail.Cantidad)
            {
                throw new ArgumentException($"Stock insuficiente para {producto.Nombre}. Disponible: {producto.Stock}.");
            }

            productos[producto.Id] = producto;
        }

        var subtotal = groupedDetails.Sum(detail =>
        {
            var producto = productos[detail.ProductoId];
            return producto.Precio * detail.Cantidad;
        });

        if (request.Descuento > subtotal)
        {
            throw new ArgumentException("El descuento no puede superar el subtotal.");
        }

        var iva = Math.Round(subtotal * IvaRate, 2);
        var total = subtotal + iva - request.Descuento;
        var now = DateTime.UtcNow;

        var venta = new Venta
        {
            ClienteId = request.ClienteId,
            UsuarioId = usuarioId,
            Fecha = now,
            Subtotal = subtotal,
            IVA = iva,
            Descuento = request.Descuento,
            Total = total,
            Factura = new Factura
            {
                NumeroFactura = GenerateInvoiceNumber(now),
                FechaEmision = now,
                Total = total,
                Estado = "Emitida"
            }
        };

        foreach (var detail in groupedDetails)
        {
            var producto = productos[detail.ProductoId];
            var lineSubtotal = producto.Precio * detail.Cantidad;

            producto.Stock -= detail.Cantidad;
            _unitOfWork.Productos.Update(producto);

            venta.Detalles.Add(new DetalleVenta
            {
                ProductoId = producto.Id,
                Cantidad = detail.Cantidad,
                PrecioUnitario = producto.Precio,
                Subtotal = lineSubtotal
            });

            await _unitOfWork.MovimientosStock.AddAsync(new MovimientoStock
            {
                ProductoId = producto.Id,
                UsuarioId = usuarioId,
                Fecha = now,
                Tipo = "Salida",
                Cantidad = detail.Cantidad,
                StockAnterior = producto.Stock + detail.Cantidad,
                StockNuevo = producto.Stock,
                Motivo = "Venta confirmada",
                Referencia = venta.Factura.NumeroFactura
            }, cancellationToken);
        }

        await _unitOfWork.Ventas.AddAsync(venta, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(venta.Id, cancellationToken);
    }

    private async Task<List<VentaDto>> MapVentasAsync(IEnumerable<Venta> ventas, CancellationToken cancellationToken)
    {
        var ventasList = ventas.ToList();
        var clientes = (await _unitOfWork.Clientes.GetAllAsync(cancellationToken))
            .ToDictionary(cliente => cliente.Id, cliente => cliente.Nombre);
        var usuarios = (await _unitOfWork.Usuarios.GetAllAsync(cancellationToken))
            .ToDictionary(usuario => usuario.Id, usuario => usuario.Nombre);
        var productos = (await _unitOfWork.Productos.GetAllAsync(cancellationToken))
            .ToDictionary(producto => producto.Id, producto => producto.Nombre);
        var detalles = await _unitOfWork.DetallesVenta.GetAllAsync(cancellationToken);
        var facturas = await _unitOfWork.Facturas.GetAllAsync(cancellationToken);

        var detailsBySale = detalles
            .GroupBy(detalle => detalle.VentaId)
            .ToDictionary(group => group.Key, group => group.ToList());
        var invoicesBySale = facturas.ToDictionary(factura => factura.VentaId);

        return ventasList
            .Select(venta =>
            {
                detailsBySale.TryGetValue(venta.Id, out var saleDetails);
                invoicesBySale.TryGetValue(venta.Id, out var factura);

                return new VentaDto
                {
                    Id = venta.Id,
                    ClienteId = venta.ClienteId,
                    ClienteNombre = clientes.TryGetValue(venta.ClienteId, out var clienteNombre) ? clienteNombre : "Cliente no encontrado",
                    UsuarioId = venta.UsuarioId,
                    UsuarioNombre = usuarios.TryGetValue(venta.UsuarioId, out var usuarioNombre) ? usuarioNombre : "Usuario no encontrado",
                    Fecha = venta.Fecha,
                    Subtotal = venta.Subtotal,
                    IVA = venta.IVA,
                    Descuento = venta.Descuento,
                    Total = venta.Total,
                    Factura = factura is null ? null : new FacturaVentaDto
                    {
                        Id = factura.Id,
                        NumeroFactura = factura.NumeroFactura,
                        FechaEmision = factura.FechaEmision,
                        Total = factura.Total,
                        Estado = factura.Estado
                    },
                    Detalles = (saleDetails ?? new List<DetalleVenta>())
                        .Select(detalle => new DetalleVentaDto
                        {
                            Id = detalle.Id,
                            ProductoId = detalle.ProductoId,
                            ProductoNombre = productos.TryGetValue(detalle.ProductoId, out var productoNombre) ? productoNombre : "Producto no encontrado",
                            Cantidad = detalle.Cantidad,
                            PrecioUnitario = detalle.PrecioUnitario,
                            Subtotal = detalle.Subtotal
                        })
                        .ToList()
                };
            })
            .ToList();
    }

    private static string GenerateInvoiceNumber(DateTime utcDate) =>
        $"001-001-{utcDate:yyyyMMddHHmmssfff}";
}
