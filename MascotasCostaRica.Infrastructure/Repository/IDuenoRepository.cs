using MascotasCostaRica.Domain.Entidades;

namespace MascotasCostaRica.Infrastructure.Repository;

public interface IDuenoRepository : IRepository<Dueno>
{
    Task<bool> TieneMascotasAsync(int id, CancellationToken cancellationToken = default);
}
