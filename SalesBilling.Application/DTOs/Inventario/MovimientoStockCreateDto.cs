using System.ComponentModel.DataAnnotations;

namespace SalesBilling.Application.DTOs.Inventario;

public class MovimientoStockCreateDto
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
