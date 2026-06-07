using System.ComponentModel.DataAnnotations;

namespace SalesBilling.Client.Models;

public class CategoriaModel
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int ProductosCount { get; set; }
}

public class CategoriaFormModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
}
