using System.ComponentModel.DataAnnotations;

namespace SalesBilling.Client.Models;

public class ClienteModel
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }
}

public class ClienteFormModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(140, ErrorMessage = "El nombre no puede superar 140 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El documento es obligatorio.")]
    [MaxLength(40, ErrorMessage = "El documento no puede superar 40 caracteres.")]
    public string Documento { get; set; } = string.Empty;

    [MaxLength(40, ErrorMessage = "El telefono no puede superar 40 caracteres.")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "El formato del email no es valido.")]
    [MaxLength(160, ErrorMessage = "El email no puede superar 160 caracteres.")]
    public string? Email { get; set; }

    [MaxLength(240, ErrorMessage = "La direccion no puede superar 240 caracteres.")]
    public string? Direccion { get; set; }
}
