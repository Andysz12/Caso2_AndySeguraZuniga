using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitasController : ControllerBase
{
    private readonly ICitaServicio _citaServicio;

    public CitasController(ICitaServicio citaServicio)
    {
        _citaServicio = citaServicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<CitaDto>>> ObtenerTodas(CancellationToken cancellationToken)
    {
        return Ok(await _citaServicio.ObtenerCitasAsync(cancellationToken));
    }

    [HttpGet("futuras")]
    public async Task<ActionResult<List<CitaDto>>> ObtenerFuturas(CancellationToken cancellationToken)
    {
        return Ok(await _citaServicio.ObtenerCitasFuturasAsync(cancellationToken));
    }

    [HttpGet("mascota/{mascotaId:int}")]
    public async Task<ActionResult<List<CitaDto>>> ObtenerHistorial(int mascotaId, CancellationToken cancellationToken)
    {
        return Ok(await _citaServicio.ObtenerHistorialPorMascotaAsync(mascotaId, cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Agendar(CitaDto cita, CancellationToken cancellationToken)
    {
        var respuesta = await _citaServicio.AgendarCitaAsync(cita, cancellationToken);
        return StatusCode(respuesta.Codigo, respuesta);
    }
}
