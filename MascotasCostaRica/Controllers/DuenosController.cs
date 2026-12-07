using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.Controllers;

public class DuenosController : Controller
{
    private readonly IDuenoServicio _duenoServicio;

    public DuenosController(IDuenoServicio duenoServicio)
    {
        _duenoServicio = duenoServicio;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var duenos = await _duenoServicio.ObtenerDuenosAsync(cancellationToken);
        return View(duenos);
    }

    public IActionResult Crear()
    {
        return View(new DuenoDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(DuenoDto dueno, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(dueno);
        }

        var respuesta = await _duenoServicio.CrearDuenoAsync(dueno, cancellationToken);
        if (!respuesta.EsCorrecto)
        {
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            return View(dueno);
        }

        TempData["Mensaje"] = respuesta.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id, CancellationToken cancellationToken)
    {
        var dueno = await _duenoServicio.ObtenerDuenoPorIdAsync(id, cancellationToken);
        return dueno is null ? NotFound() : View(dueno);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(DuenoDto dueno, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(dueno);
        }

        var respuesta = await _duenoServicio.ActualizarDuenoAsync(dueno, cancellationToken);
        if (!respuesta.EsCorrecto)
        {
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            return View(dueno);
        }

        TempData["Mensaje"] = respuesta.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        var respuesta = await _duenoServicio.EliminarDuenoAsync(id, cancellationToken);
        TempData[respuesta.EsCorrecto ? "Mensaje" : "Error"] = respuesta.Mensaje;
        return RedirectToAction(nameof(Index));
    }
}
