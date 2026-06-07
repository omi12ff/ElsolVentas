using System.ComponentModel.DataAnnotations;

namespace SalesBilling.Client.Models;

public class MovimientoStockModel
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public int? UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public int StockAnterior { get; set; }
    public int StockNuevo { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string? Referencia { get; set; }
}

public class MovimientoStockCreateModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
    public int Cantidad { get; set; }

    [Required(ErrorMessage = "El motivo es obligatorio.")]
    [MaxLength(240, ErrorMessage = "El motivo no puede superar 240 caracteres.")]
    public string Motivo { get; set; } = string.Empty;

    [MaxLength(80, ErrorMessage = "La referencia no puede superar 80 caracteres.")]
    public string? Referencia { get; set; }
}
