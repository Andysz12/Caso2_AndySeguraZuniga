using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MascotasCostaRica.Controllers;

public class MascotasController : Controller
{
    private readonly IMascotaServicio _mascotaServicio;
    private readonly IDuenoServicio _duenoServicio;

    public MascotasController(IMascotaServicio mascotaServicio, IDuenoServicio duenoServicio)
    {
        _mascotaServicio = mascotaServicio;
        _duenoServicio = duenoServicio;
    }

    public async Task<IActionResult> Index(int? duenoId, CancellationToken cancellationToken)
    {
        var mascotas = duenoId.HasValue
            ? await _mascotaServicio.ObtenerMascotasPorDuenoAsync(duenoId.Value, cancellationToken)
            : await _mascotaServicio.ObtenerMascotasAsync(cancellationToken);

        ViewBag.Duenos = new SelectList(
            await _duenoServicio.ObtenerDuenosAsync(cancellationToken),
            "Id", "Nombre", duenoId);
        ViewBag.DuenoId = duenoId;
        return View(mascotas);
    }

    public async Task<IActionResult> Crear(CancellationToken cancellationToken)
    {
        await CargarDuenos(null, cancellationToken);
        return View(new MascotaDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(MascotaDto mascota, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await CargarDuenos(mascota.DuenoId, cancellationToken);
            return View(mascota);
        }

        var respuesta = await _mascotaServicio.CrearMascotaAsync(mascota, cancellationToken);
        if (!respuesta.EsCorrecto)
        {
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            await CargarDuenos(mascota.DuenoId, cancellationToken);
            return View(mascota);
        }

        TempData["Mensaje"] = respuesta.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id, CancellationToken cancellationToken)
    {
        var mascota = await _mascotaServicio.ObtenerMascotaPorIdAsync(id, cancellationToken);
        if (mascota is null) return NotFound();

        await CargarDuenos(mascota.DuenoId, cancellationToken);
        return View(mascota);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(MascotaDto mascota, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await CargarDuenos(mascota.DuenoId, cancellationToken);
            return View(mascota);
        }

        var respuesta = await _mascotaServicio.ActualizarMascotaAsync(mascota, cancellationToken);
        if (!respuesta.EsCorrecto)
        {
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            await CargarDuenos(mascota.DuenoId, cancellationToken);
            return View(mascota);
        }

        TempData["Mensaje"] = respuesta.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        var respuesta = await _mascotaServicio.EliminarMascotaAsync(id, cancellationToken);
        TempData[respuesta.EsCorrecto ? "Mensaje" : "Error"] = respuesta.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarDuenos(int? seleccionado, CancellationToken cancellationToken)
    {
        ViewBag.Duenos = new SelectList(
            await _duenoServicio.ObtenerDuenosAsync(cancellationToken),
            "Id", "Nombre", seleccionado);
    }
}
