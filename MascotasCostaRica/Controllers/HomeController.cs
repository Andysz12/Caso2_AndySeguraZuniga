using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Error()
    {
        return View("Error");
    }
}
