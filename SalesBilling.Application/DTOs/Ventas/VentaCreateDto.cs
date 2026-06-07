using System.ComponentModel.DataAnnotations;

namespace SalesBilling.Application.DTOs.Ventas;

public class VentaCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente.")]
    public int ClienteId { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El descuento no puede ser negativo.")]
    public decimal Descuento { get; set; }

    [Required(ErrorMessage = "Debe agregar al menos un producto.")]
    [MinLength(1, ErrorMessage = "Debe agregar al menos un producto.")]
    public List<VentaDetalleCreateDto> Detalles { get; set; } = new();
}
