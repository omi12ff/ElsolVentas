using System.ComponentModel.DataAnnotations;

namespace SalesBilling.Application.DTOs.Ventas;

public class VentaDetalleCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
    public int Cantidad { get; set; }
}
