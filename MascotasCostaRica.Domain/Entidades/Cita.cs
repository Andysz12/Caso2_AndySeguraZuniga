namespace MascotasCostaRica.Domain.Entidades;

public class Cita
{
    public int Id { get; set; }

    public int MascotaId { get; set; }

    public DateTime FechaHora { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public virtual Mascota? Mascota { get; set; }
}
