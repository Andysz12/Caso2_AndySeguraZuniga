using MascotasCostaRica.Domain.Entidades;
using MascotasCostaRica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Infrastructure.Repository;

public class MascotaRepository : Repository<Mascota>, IMascotaRepository
{
    public MascotaRepository(ApplicationDbContext context) : base(context)
    {
    }

    protected override IQueryable<Mascota> Consulta()
    {
        return _context.Mascotas.AsNoTracking().Include(m => m.Dueno);
    }

    public async Task<List<Mascota>> ObtenerPorDuenoAsync(int duenoId, CancellationToken cancellationToken = default)
    {
        return await _context.Mascotas
            .AsNoTracking()
            .Include(m => m.Dueno)
            .Where(m => m.DuenoId == duenoId)
            .OrderBy(m => m.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteDuenoAsync(int duenoId, CancellationToken cancellationToken = default)
    {
        return await _context.Duenos.AnyAsync(d => d.Id == duenoId, cancellationToken);
    }
}
