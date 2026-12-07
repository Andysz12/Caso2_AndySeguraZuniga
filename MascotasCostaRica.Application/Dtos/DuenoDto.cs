using System.ComponentModel.DataAnnotations;

namespace MascotasCostaRica.Application.Dtos;

public class DuenoDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del dueño es obligatorio.")]
    [StringLength(120, ErrorMessage = "El nombre no puede superar 120 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(@"^\d{8}$", ErrorMessage = "El teléfono debe contener exactamente 8 dígitos.")]
    public string Telefono { get; set; } = string.Empty;
}
