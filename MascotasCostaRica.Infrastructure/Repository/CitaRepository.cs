using MascotasCostaRica.Domain.Entidades;
using MascotasCostaRica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Infrastructure.Repository;

public class CitaRepository : Repository<Cita>, ICitaRepository
{
    public CitaRepository(ApplicationDbContext context) : base(context)
    {
    }

    protected override IQueryable<Cita> Consulta()
    {
        return _context.Citas.AsNoTracking().Include(c => c.Mascota);
    }

    public async Task<List<Cita>> ObtenerCitasFuturasAsync(DateTime desde, CancellationToken cancellationToken = default)
    {
        return await _context.Citas
            .AsNoTracking()
            .Include(c => c.Mascota)
            .Where(c => c.FechaHora >= desde)
            .OrderBy(c => c.FechaHora)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Cita>> ObtenerHistorialPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default)
    {
        return await _context.Citas
            .AsNoTracking()
            .Include(c => c.Mascota)
            .Where(c => c.MascotaId == mascotaId)
            .OrderByDescending(c => c.FechaHora)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteMascotaAsync(int mascotaId, CancellationToken cancellationToken = default)
    {
        return await _context.Mascotas.AnyAsync(m => m.Id == mascotaId, cancellationToken);
    }

    public async Task<bool> ExisteCitaDuplicadaAsync(int mascotaId, DateTime fechaHora, CancellationToken cancellationToken = default)
    {
        return await _context.Citas.AnyAsync(
            c => c.MascotaId == mascotaId && c.FechaHora == fechaHora,
            cancellationToken);
    }
}
