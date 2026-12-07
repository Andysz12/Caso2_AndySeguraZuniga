namespace MascotasCostaRica.Domain.Entidades;

public class Dueno
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public virtual ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
}
