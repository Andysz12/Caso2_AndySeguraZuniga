using System.ComponentModel.DataAnnotations;

namespace MascotasCostaRica.Application.Dtos;

public class MascotaDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la mascota es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La especie es obligatoria.")]
    [StringLength(60, ErrorMessage = "La especie no puede superar 60 caracteres.")]
    public string Especie { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "La edad debe ser igual o mayor que cero.")]
    public int Edad { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un dueño.")]
    public int DuenoId { get; set; }

    public string? NombreDueno { get; set; }
}
