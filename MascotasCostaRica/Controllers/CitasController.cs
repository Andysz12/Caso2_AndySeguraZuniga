using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MascotasCostaRica.Controllers;

public class CitasController : Controller
{
    private readonly ICitaServicio _citaServicio;
    private readonly IMascotaServicio _mascotaServicio;

    public CitasController(ICitaServicio citaServicio, IMascotaServicio mascotaServicio)
    {
        _citaServicio = citaServicio;
        _mascotaServicio = mascotaServicio;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var citas = await _citaServicio.ObtenerCitasFuturasAsync(cancellationToken);
        return View(citas);
    }

    public async Task<IActionResult> Historial(int mascotaId, CancellationToken cancellationToken)
    {
        var mascota = await _mascotaServicio.ObtenerMascotaPorIdAsync(mascotaId, cancellationToken);
        if (mascota is null) return NotFound();

        ViewBag.Mascota = mascota;
        var citas = await _citaServicio.ObtenerHistorialPorMascotaAsync(mascotaId, cancellationToken);
        return View(citas);
    }

    public async Task<IActionResult> Crear(CancellationToken cancellationToken)
    {
        await CargarMascotas(null, cancellationToken);
        return View(new CitaDto { FechaHora = DateTime.Now.AddHours(1) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CitaDto cita, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await CargarMascotas(cita.MascotaId, cancellationToken);
            return View(cita);
        }

        var respuesta = await _citaServicio.AgendarCitaAsync(cita, cancellationToken);
        if (!respuesta.EsCorrecto)
        {
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            await CargarMascotas(cita.MascotaId, cancellationToken);
            return View(cita);
        }

        TempData["Mensaje"] = respuesta.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarMascotas(int? seleccionada, CancellationToken cancellationToken)
    {
        var mascotas = await _mascotaServicio.ObtenerMascotasAsync(cancellationToken);
        ViewBag.Mascotas = new SelectList(
            mascotas.Select(m => new { m.Id, NombreCompleto = $"{m.Nombre} ({m.Especie})" }),
            "Id", "NombreCompleto", seleccionada);
    }
}
