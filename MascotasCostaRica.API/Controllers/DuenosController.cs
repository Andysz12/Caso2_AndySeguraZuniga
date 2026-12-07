using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DuenosController : ControllerBase
{
    private readonly IDuenoServicio _duenoServicio;

    public DuenosController(IDuenoServicio duenoServicio)
    {
        _duenoServicio = duenoServicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<DuenoDto>>> ObtenerTodos(CancellationToken cancellationToken)
    {
        return Ok(await _duenoServicio.ObtenerDuenosAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DuenoDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var dueno = await _duenoServicio.ObtenerDuenoPorIdAsync(id, cancellationToken);
        return dueno is null ? NotFound() : Ok(dueno);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(DuenoDto dueno, CancellationToken cancellationToken)
    {
        var respuesta = await _duenoServicio.CrearDuenoAsync(dueno, cancellationToken);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, DuenoDto dueno, CancellationToken cancellationToken)
    {
        if (id != dueno.Id) return BadRequest("El ID de la ruta no coincide con el ID del objeto.");

        var respuesta = await _duenoServicio.ActualizarDuenoAsync(dueno, cancellationToken);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        var respuesta = await _duenoServicio.EliminarDuenoAsync(id, cancellationToken);
        return StatusCode(respuesta.Codigo, respuesta);
    }
}
