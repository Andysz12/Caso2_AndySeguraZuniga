using System.ComponentModel.DataAnnotations;

namespace MascotasCostaRica.Application.Dtos;

public class CitaDto
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una mascota.")]
    public int MascotaId { get; set; }

    [Required(ErrorMessage = "La fecha y hora son obligatorias.")]
    public DateTime? FechaHora { get; set; }

    [Required(ErrorMessage = "El motivo de la cita es obligatorio.")]
    [StringLength(500, ErrorMessage = "El motivo no puede superar 500 caracteres.")]
    public string Motivo { get; set; } = string.Empty;

    public string? NombreMascota { get; set; }

    public string? EspecieMascota { get; set; }
}
