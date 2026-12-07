using MascotasCostaRica.Domain.Entidades;

namespace MascotasCostaRica.Infrastructure.Repository;

public interface ICitaRepository : IRepository<Cita>
{
    Task<List<Cita>> ObtenerCitasFuturasAsync(DateTime desde, CancellationToken cancellationToken = default);

    Task<List<Cita>> ObtenerHistorialPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default);

    Task<bool> ExisteMascotaAsync(int mascotaId, CancellationToken cancellationToken = default);

    Task<bool> ExisteCitaDuplicadaAsync(
        int mascotaId,
        DateTime fechaHora,
        CancellationToken cancellationToken = default);
}
