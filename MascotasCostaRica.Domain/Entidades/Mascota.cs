namespace MascotasCostaRica.Domain.Entidades;

public class Mascota
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Especie { get; set; } = string.Empty;

    public int Edad { get; set; }

    public int DuenoId { get; set; }

    public virtual Dueno? Dueno { get; set; }

    public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();
}
