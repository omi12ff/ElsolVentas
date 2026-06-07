using System.Globalization;
using System.Text;
using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.DTOs.Reportes;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Application.Services;

public class ReporteService : IReporteService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReporteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ReporteVentaResumenDto> GetVentasAsync(
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        int? clienteId = null,
        int topProductos = 10,
        CancellationToken cancellationToken = default)
    {
        var clientes = await _unitOfWork.Clientes.GetAllAsync(cancellationToken);
        var ventas = await _unitOfWork.Ventas.GetAllAsync(cancellationToken);
        var facturas = await _unitOfWork.Facturas.GetAllAsync(cancellationToken);
        var detalles = await _unitOfWork.DetallesVenta.GetAllAsync(cancellationToken);
        var productos = await _unitOfWork.Productos.GetAllAsync(cancellationToken);

        var clientesById = clientes.ToDictionary(cliente => cliente.Id);
        var productosById = productos.ToDictionary(producto => producto.Id);
        var facturasActivasByVentaId = facturas
            .Where(factura => !factura.Estado.Equals("Anulada", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(factura => factura.VentaId);

        var query = ventas
            .Where(venta => facturasActivasByVentaId.ContainsKey(venta.Id))
            .AsEnumerable();

        if (fechaDesde is not null)
        {
            query = query.Where(venta => venta.Fecha.Date >= fechaDesde.Value.Date);
        }

        if (fechaHasta is not null)
        {
            query = query.Where(venta => venta.Fecha.Date <= fechaHasta.Value.Date);
        }

        if (clienteId is not null && clienteId > 0)
        {
            query = query.Where(venta => venta.ClienteId == clienteId);
        }

        var filteredSales = query.ToList();
        var filteredSaleIds = filteredSales.Select(venta => venta.Id).ToHashSet();
        var filteredDetails = detalles
            .Where(detalle => filteredSaleIds.Contains(detalle.VentaId))
            .ToList();

        var total = filteredSales.Sum(venta => venta.Total);
        var salesByClient = filteredSales
            .GroupBy(venta => venta.ClienteId)
            .Select(group => new ReporteVentaClienteDto
            {
                ClienteId = group.Key,
                ClienteNombre = clientesById.TryGetValue(group.Key, out var cliente)
                    ? cliente.Nombre
                    : "Cliente no encontrado",
                CantidadVentas = group.Count(),
                TotalVendido = group.Sum(venta => venta.Total)
            })
            .OrderByDescending(item => item.TotalVendido)
            .ToList();

        var topProducts = filteredDetails
            .GroupBy(detalle => detalle.ProductoId)
            .Select(group => new ReporteProductoVendidoDto
            {
                ProductoId = group.Key,
                ProductoNombre = productosById.TryGetValue(group.Key, out var producto)
                    ? producto.Nombre
                    : "Producto no encontrado",
                CantidadVendida = group.Sum(detalle => detalle.Cantidad),
                TotalVendido = group.Sum(detalle => detalle.Subtotal)
            })
            .OrderByDescending(item => item.CantidadVendida)
            .ThenByDescending(item => item.TotalVendido)
            .Take(topProductos <= 0 ? 10 : topProductos)
            .ToList();

        return new ReporteVentaResumenDto
        {
            FechaDesde = fechaDesde,
            FechaHasta = fechaHasta,
            ClienteId = clienteId,
            ClienteNombre = clienteId is not null && clientesById.TryGetValue(clienteId.Value, out var selectedClient)
                ? selectedClient.Nombre
                : "Todos los clientes",
            CantidadVentas = filteredSales.Count,
            TotalVendido = total,
            PromedioVenta = filteredSales.Count == 0 ? 0 : Math.Round(total / filteredSales.Count, 2),
            VentasPorCliente = salesByClient,
            ProductosMasVendidos = topProducts,
            TotalesPorDia = filteredSales
                .GroupBy(venta => venta.Fecha.Date)
                .OrderBy(group => group.Key)
                .Select(group => new ReporteTotalPeriodoDto
                {
                    Periodo = group.Key.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    CantidadVentas = group.Count(),
                    TotalVendido = group.Sum(venta => venta.Total)
                })
                .ToList(),
            TotalesPorMes = filteredSales
                .GroupBy(venta => new DateTime(venta.Fecha.Year, venta.Fecha.Month, 1))
                .OrderBy(group => group.Key)
                .Select(group => new ReporteTotalPeriodoDto
                {
                    Periodo = group.Key.ToString("MM/yyyy", CultureInfo.InvariantCulture),
                    CantidadVentas = group.Count(),
                    TotalVendido = group.Sum(venta => venta.Total)
                })
                .ToList()
        };
    }

    public async Task<byte[]> ExportVentasPdfAsync(
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        int? clienteId = null,
        CancellationToken cancellationToken = default)
    {
        var reporte = await GetVentasAsync(fechaDesde, fechaHasta, clienteId, 10, cancellationToken);
        var lines = new List<string>
        {
            $"Periodo: {FormatDate(fechaDesde)} - {FormatDate(fechaHasta)}",
            $"Cliente: {reporte.ClienteNombre}",
            $"Ventas: {reporte.CantidadVentas}",
            $"Total vendido: {FormatMoney(reporte.TotalVendido)}",
            $"Promedio: {FormatMoney(reporte.PromedioVenta)}",
            string.Empty,
            "Productos mas vendidos"
        };

        foreach (var producto in reporte.ProductosMasVendidos)
        {
            lines.Add($"{producto.ProductoNombre} | Cantidad {producto.CantidadVendida} | Total {FormatMoney(producto.TotalVendido)}");
        }

        lines.Add(string.Empty);
        lines.Add("Ventas por cliente");

        foreach (var cliente in reporte.VentasPorCliente)
        {
            lines.Add($"{cliente.ClienteNombre} | Ventas {cliente.CantidadVentas} | Total {FormatMoney(cliente.TotalVendido)}");
        }

        return CreatePdf("SalesBilling - Reporte de ventas", lines);
    }

    public async Task<byte[]> ExportVentasExcelAsync(
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        int? clienteId = null,
        CancellationToken cancellationToken = default)
    {
        var reporte = await GetVentasAsync(fechaDesde, fechaHasta, clienteId, 50, cancellationToken);
        var csv = new StringBuilder();

        csv.AppendLine("Reporte de ventas");
        csv.AppendLine($"Periodo;{FormatDate(fechaDesde)};{FormatDate(fechaHasta)}");
        csv.AppendLine($"Cliente;{EscapeCsv(reporte.ClienteNombre)}");
        csv.AppendLine($"Cantidad ventas;{reporte.CantidadVentas}");
        csv.AppendLine($"Total vendido;{reporte.TotalVendido}");
        csv.AppendLine();
        csv.AppendLine("Productos mas vendidos");
        csv.AppendLine("Producto;Cantidad;Total");
        foreach (var producto in reporte.ProductosMasVendidos)
        {
            csv.AppendLine($"{EscapeCsv(producto.ProductoNombre)};{producto.CantidadVendida};{producto.TotalVendido}");
        }

        csv.AppendLine();
        csv.AppendLine("Totales por dia");
        csv.AppendLine("Dia;Ventas;Total");
        foreach (var dia in reporte.TotalesPorDia)
        {
            csv.AppendLine($"{dia.Periodo};{dia.CantidadVentas};{dia.TotalVendido}");
        }

        csv.AppendLine();
        csv.AppendLine("Totales por mes");
        csv.AppendLine("Mes;Ventas;Total");
        foreach (var mes in reporte.TotalesPorMes)
        {
            csv.AppendLine($"{mes.Periodo};{mes.CantidadVentas};{mes.TotalVendido}");
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }

    private static byte[] CreatePdf(string title, IReadOnlyList<string> lines)
    {
        var contentBuilder = new StringBuilder();
        contentBuilder.AppendLine("BT");
        contentBuilder.AppendLine("/F1 18 Tf");
        contentBuilder.AppendLine("50 780 Td");
        contentBuilder.AppendLine($"({EscapePdfText(title)}) Tj");
        contentBuilder.AppendLine("/F1 10 Tf");
        contentBuilder.AppendLine("0 -24 Td");

        foreach (var line in lines.Take(42))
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

    private static string FormatMoney(decimal value) =>
        $"Gs. {value:N0}";

    private static string FormatDate(DateTime? value) =>
        value?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "Sin filtro";

    private static string EscapeCsv(string value) =>
        value.Contains(';') || value.Contains('"') || value.Contains('\n')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;

    private static string EscapePdfText(string value)
    {
        var normalized = value
            .Replace("\\", "\\\\")
            .Replace("(", "\\(")
            .Replace(")", "\\)");

        return string.Concat(normalized.Select(character => character <= 127 ? character : '?'));
    }
}
