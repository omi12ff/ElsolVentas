namespace SalesBilling.Application.DTOs.Categorias;

public class CategoriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int ProductosCount { get; set; }
}
