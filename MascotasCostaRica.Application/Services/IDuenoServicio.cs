using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Application.Services;

public interface IDuenoServicio
{
    Task<List<DuenoDto>> ObtenerDuenosAsync(CancellationToken cancellationToken = default);
    Task<DuenoDto?> ObtenerDuenoPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Respuesta<DuenoDto>> CrearDuenoAsync(DuenoDto dueno, CancellationToken cancellationToken = default);
    Task<Respuesta<DuenoDto>> ActualizarDuenoAsync(DuenoDto dueno, CancellationToken cancellationToken = default);
    Task<Respuesta<DuenoDto>> EliminarDuenoAsync(int id, CancellationToken cancellationToken = default);
}
