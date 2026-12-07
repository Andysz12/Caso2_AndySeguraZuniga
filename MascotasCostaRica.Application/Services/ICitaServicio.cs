using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Application.Services;

public interface ICitaServicio
{
    Task<List<CitaDto>> ObtenerCitasAsync(CancellationToken cancellationToken = default);
    Task<List<CitaDto>> ObtenerCitasFuturasAsync(CancellationToken cancellationToken = default);
    Task<List<CitaDto>> ObtenerHistorialPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default);
    Task<Respuesta<CitaDto>> AgendarCitaAsync(CitaDto cita, CancellationToken cancellationToken = default);
}
