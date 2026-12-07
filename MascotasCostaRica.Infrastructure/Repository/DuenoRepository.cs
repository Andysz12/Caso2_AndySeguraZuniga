using MascotasCostaRica.Domain.Entidades;
using MascotasCostaRica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Infrastructure.Repository;

public class DuenoRepository : Repository<Dueno>, IDuenoRepository
{
    public DuenoRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<bool> TieneMascotasAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Mascotas
            .AnyAsync(m => m.DuenoId == id, cancellationToken);
    }
}
