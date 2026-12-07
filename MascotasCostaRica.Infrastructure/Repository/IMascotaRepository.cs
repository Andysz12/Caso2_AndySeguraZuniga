using MascotasCostaRica.Domain.Entidades;

namespace MascotasCostaRica.Infrastructure.Repository;

public interface IMascotaRepository : IRepository<Mascota>
{
    Task<List<Mascota>> ObtenerPorDuenoAsync(int duenoId, CancellationToken cancellationToken = default);

    Task<bool> ExisteDuenoAsync(int duenoId, CancellationToken cancellationToken = default);
}
