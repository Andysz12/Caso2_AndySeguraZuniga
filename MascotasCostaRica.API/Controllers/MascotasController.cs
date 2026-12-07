using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MascotasController : ControllerBase
{
    private readonly IMascotaServicio _mascotaServicio;

    public MascotasController(IMascotaServicio mascotaServicio)
    {
        _mascotaServicio = mascotaServicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<MascotaDto>>> ObtenerTodas(CancellationToken cancellationToken)
    {
        return Ok(await _mascotaServicio.ObtenerMascotasAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MascotaDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var mascota = await _mascotaServicio.ObtenerMascotaPorIdAsync(id, cancellationToken);
        return mascota is null ? NotFound() : Ok(mascota);
    }

    [HttpGet("dueno/{duenoId:int}")]
    public async Task<ActionResult<List<MascotaDto>>> ObtenerPorDueno(int duenoId, CancellationToken cancellationToken)
    {
        return Ok(await _mascotaServicio.ObtenerMascotasPorDuenoAsync(duenoId, cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(MascotaDto mascota, CancellationToken cancellationToken)
    {
        var respuesta = await _mascotaServicio.CrearMascotaAsync(mascota, cancellationToken);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, MascotaDto mascota, CancellationToken cancellationToken)
    {
        if (id != mascota.Id) return BadRequest("El ID de la ruta no coincide con el ID del objeto.");

        var respuesta = await _mascotaServicio.ActualizarMascotaAsync(mascota, cancellationToken);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        var respuesta = await _mascotaServicio.EliminarMascotaAsync(id, cancellationToken);
        return StatusCode(respuesta.Codigo, respuesta);
    }
}
