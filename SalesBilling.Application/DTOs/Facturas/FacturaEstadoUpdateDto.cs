using System.ComponentModel.DataAnnotations;

namespace SalesBilling.Application.DTOs.Facturas;

public class FacturaEstadoUpdateDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [MaxLength(40, ErrorMessage = "El estado no puede superar 40 caracteres.")]
    public string Estado { get; set; } = string.Empty;
}
