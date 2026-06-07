using System.Globalization;
using System.Text;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.DTOs.Facturas;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Application.Services;

public class FacturaService : IFacturaService
{
    private static readonly HashSet<string> AllowedStates = new(StringComparer.OrdinalIgnoreCase)
    {
        "Emitida",
        "Pendiente",
        "Pagada",
        "Anulada"
    };

    private readonly IUnitOfWork _unitOfWork;

    public FacturaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<FacturaDto>> GetAllAsync(
        string? numeroFactura = null,
        int? clienteId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        string? estado = null,
        CancellationToken cancellationToken = default)
    {
        var facturas = await _unitOfWork.Facturas.GetAllAsync(cancellationToken);
        var ventas = await _unitOfWork.Ventas.GetAllAsync(cancellationToken);
        var ventasById = ventas.ToDictionary(venta => venta.Id);

        var query = facturas.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(numeroFactura))
        {
            var term = numeroFactura.Trim();
            query = query.Where(factura => factura.NumeroFactura.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (clienteId is not null && clienteId > 0)
        {
            query = query.Where(factura =>
                ventasById.TryGetValue(factura.VentaId, out var venta) && venta.ClienteId == clienteId);
        }

        if (fechaDesde is not null)
        {
            query = query.Where(factura => factura.FechaEmision.Date >= fechaDesde.Value.Date);
        }

        if (fechaHasta is not null)
        {
            query = query.Where(factura => factura.FechaEmision.Date <= fechaHasta.Value.Date);
        }

        if (!string.IsNullOrWhiteSpace(estado))
        {
            query = query.Where(factura => string.Equals(factura.Estado, estado.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        return await MapFacturasAsync(
            query.OrderByDescending(factura => factura.FechaEmision).ToList(),
            cancellationToken);
    }

    public async Task<FacturaDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var factura = await _unitOfWork.Facturas.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Factura no encontrada.");

        return (await MapFacturasAsync(new[] { factura }, cancellationToken)).Single();
    }

    public async Task<byte[]> GeneratePdfAsync(int id, CancellationToken cancellationToken = default)
    {
        var factura = await GetByIdAsync(id, cancellationToken);

        return CreatePdf(factura);
    }

    public async Task<FacturaDto> UpdateEstadoAsync(
        int id,
        string estado,
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        var normalizedState = NormalizeState(estado);
        if (normalizedState.Equals("Anulada", StringComparison.OrdinalIgnoreCase))
        {
            return await AnularAsync(id, usuarioId, cancellationToken);
        }

        var factura = await _unitOfWork.Facturas.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Factura no encontrada.");

        if (factura.Estado.Equals("Anulada", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("No se puede cambiar el estado de una factura anulada.");
        }

        factura.Estado = normalizedState;
        _unitOfWork.Facturas.Update(factura);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<FacturaDto> AnularAsync(int id, int usuarioId, CancellationToken cancellationToken = default)
    {
        var factura = await _unitOfWork.Facturas.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Factura no encontrada.");

        if (factura.Estado.Equals("Anulada", StringComparison.OrdinalIgnoreCase))
        {
            return await GetByIdAsync(id, cancellationToken);
        }

        var detalles = await _unitOfWork.DetallesVenta.FindAsync(
            detalle => detalle.VentaId == factura.VentaId,
            cancellationToken);

        foreach (var detalle in detalles)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(detalle.ProductoId, cancellationToken)
                ?? throw new KeyNotFoundException($"Producto no encontrado: {detalle.ProductoId}.");

            var previousStock = producto.Stock;
            producto.Stock += detalle.Cantidad;

            _unitOfWork.Productos.Update(producto);
            await _unitOfWork.MovimientosStock.AddAsync(new MovimientoStock
            {
                ProductoId = producto.Id,
                UsuarioId = usuarioId,
                Fecha = DateTime.UtcNow,
                Tipo = "Anulacion",
                Cantidad = detalle.Cantidad,
                StockAnterior = previousStock,
                StockNuevo = producto.Stock,
                Motivo = "Factura anulada",
                Referencia = factura.NumeroFactura
            }, cancellationToken);
        }

        factura.Estado = "Anulada";
        _unitOfWork.Facturas.Update(factura);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    private async Task<List<FacturaDto>> MapFacturasAsync(IEnumerable<Factura> facturas, CancellationToken cancellationToken)
    {
        var facturaList = facturas.ToList();
        var ventas = (await _unitOfWork.Ventas.GetAllAsync(cancellationToken)).ToDictionary(venta => venta.Id);
        var clientes = (await _unitOfWork.Clientes.GetAllAsync(cancellationToken)).ToDictionary(cliente => cliente.Id);
        var usuarios = (await _unitOfWork.Usuarios.GetAllAsync(cancellationToken)).ToDictionary(usuario => usuario.Id);
        var productos = (await _unitOfWork.Productos.GetAllAsync(cancellationToken)).ToDictionary(producto => producto.Id);
        var detalles = await _unitOfWork.DetallesVenta.GetAllAsync(cancellationToken);
        var detailsBySale = detalles
            .GroupBy(detalle => detalle.VentaId)
            .ToDictionary(group => group.Key, group => group.ToList());

        return facturaList
            .Select(factura =>
            {
                ventas.TryGetValue(factura.VentaId, out var venta);
                Cliente? cliente = null;
                Usuario? usuario = null;

                if (venta is not null)
                {
                    clientes.TryGetValue(venta.ClienteId, out cliente);
                    usuarios.TryGetValue(venta.UsuarioId, out usuario);
                }

                detailsBySale.TryGetValue(factura.VentaId, out var saleDetails);

                return new FacturaDto
                {
                    Id = factura.Id,
                    VentaId = factura.VentaId,
                    NumeroFactura = factura.NumeroFactura,
                    FechaEmision = factura.FechaEmision,
                    Total = factura.Total,
                    Estado = factura.Estado,
                    ClienteId = venta?.ClienteId ?? 0,
                    ClienteNombre = cliente?.Nombre ?? "Cliente no encontrado",
                    ClienteDocumento = cliente?.Documento ?? string.Empty,
                    ClienteEmail = cliente?.Email ?? string.Empty,
                    ClienteDireccion = cliente?.Direccion ?? string.Empty,
                    UsuarioId = venta?.UsuarioId ?? 0,
                    UsuarioNombre = usuario?.Nombre ?? "Usuario no encontrado",
                    VentaFecha = venta?.Fecha ?? factura.FechaEmision,
                    Subtotal = venta?.Subtotal ?? 0,
                    IVA = venta?.IVA ?? 0,
                    Descuento = venta?.Descuento ?? 0,
                    Detalles = (saleDetails ?? new List<DetalleVenta>())
                        .Select(detalle => new FacturaDetalleDto
                        {
                            ProductoId = detalle.ProductoId,
                            ProductoNombre = productos.TryGetValue(detalle.ProductoId, out var producto)
                                ? producto.Nombre
                                : "Producto no encontrado",
                            Cantidad = detalle.Cantidad,
                            PrecioUnitario = detalle.PrecioUnitario,
                            Subtotal = detalle.Subtotal
                        })
                        .ToList()
                };
            })
            .ToList();
    }

    private static byte[] CreatePdf(FacturaDto factura)
    {
        var lines = BuildPdfLines(factura);
        var contentBuilder = new StringBuilder();

        contentBuilder.AppendLine("BT");
        contentBuilder.AppendLine("/F1 18 Tf");
        contentBuilder.AppendLine("50 780 Td");
        contentBuilder.AppendLine($"({EscapePdfText("SalesBilling - Factura")}) Tj");
        contentBuilder.AppendLine("/F1 10 Tf");
        contentBuilder.AppendLine("0 -24 Td");

        foreach (var line in lines)
        {
            contentBuilder.AppendLine($"({EscapePdfText(line)}) Tj");
            contentBuilder.AppendLine("0 -15 Td");
        }

        contentBuilder.AppendLine("ET");
        var content = contentBuilder.ToString();

        var objects = new List<string>
        {
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
            $"<< /Length {Encoding.ASCII.GetByteCount(content)} >>\nstream\n{content}endstream"
        };

        var pdf = new StringBuilder();
        var offsets = new List<int> { 0 };
        pdf.AppendLine("%PDF-1.4");

        for (var i = 0; i < objects.Count; i++)
        {
            offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
            pdf.AppendLine($"{i + 1} 0 obj");
            pdf.AppendLine(objects[i]);
            pdf.AppendLine("endobj");
        }

        var xrefOffset = Encoding.ASCII.GetByteCount(pdf.ToString());
        pdf.AppendLine("xref");
        pdf.AppendLine($"0 {objects.Count + 1}");
        pdf.AppendLine("0000000000 65535 f ");

        for (var i = 1; i < offsets.Count; i++)
        {
            pdf.AppendLine($"{offsets[i]:0000000000} 00000 n ");
        }

        pdf.AppendLine("trailer");
        pdf.AppendLine($"<< /Size {objects.Count + 1} /Root 1 0 R >>");
        pdf.AppendLine("startxref");
        pdf.AppendLine(xrefOffset.ToString(CultureInfo.InvariantCulture));
        pdf.AppendLine("%%EOF");

        return Encoding.ASCII.GetBytes(pdf.ToString());
    }

    private static List<string> BuildPdfLines(FacturaDto factura)
    {
        var lines = new List<string>
        {
            "============================================================",
            $"Numero: {factura.NumeroFactura}",
            $"Estado: {factura.Estado}",
            $"Fecha emision: {factura.FechaEmision.ToLocalTime():dd/MM/yyyy HH:mm}",
            $"Venta: #{factura.VentaId} - {factura.VentaFecha.ToLocalTime():dd/MM/yyyy HH:mm}",
            string.Empty,
            $"Cliente: {factura.ClienteNombre}",
            $"Documento: {factura.ClienteDocumento}",
            $"Email: {factura.ClienteEmail}",
            $"Direccion: {factura.ClienteDireccion}",
            $"Vendedor: {factura.UsuarioNombre}",
            string.Empty,
            "Productos",
            "------------------------------------------------------------"
        };

        foreach (var detalle in factura.Detalles.Take(22))
        {
            lines.Add($"{detalle.Cantidad} x {detalle.ProductoNombre} | P.Unit {FormatMoney(detalle.PrecioUnitario)} | Subtotal {FormatMoney(detalle.Subtotal)}");
        }

        if (factura.Detalles.Count > 22)
        {
            lines.Add($"... {factura.Detalles.Count - 22} productos adicionales");
        }

        lines.Add("------------------------------------------------------------");
        lines.Add($"Subtotal: {FormatMoney(factura.Subtotal)}");
        lines.Add($"IVA: {FormatMoney(factura.IVA)}");
        lines.Add($"Descuento: {FormatMoney(factura.Descuento)}");
        lines.Add($"Total: {FormatMoney(factura.Total)}");
        lines.Add("============================================================");

        return lines;
    }

    private static string NormalizeState(string estado)
    {
        if (string.IsNullOrWhiteSpace(estado))
        {
            throw new ArgumentException("El estado de la factura es obligatorio.");
        }

        var normalized = estado.Trim();
        if (!AllowedStates.Contains(normalized))
        {
            throw new ArgumentException("Estado de factura no valido. Use Emitida, Pendiente, Pagada o Anulada.");
        }

        return AllowedStates.Single(state => state.Equals(normalized, StringComparison.OrdinalIgnoreCase));
    }

    private static string FormatMoney(decimal value) =>
        $"Gs. {value:N0}";

    private static string EscapePdfText(string value)
    {
        var normalized = value
            .Replace("\\", "\\\\")
            .Replace("(", "\\(")
            .Replace(")", "\\)");

        return string.Concat(normalized.Select(character => character <= 127 ? character : '?'));
    }
}
