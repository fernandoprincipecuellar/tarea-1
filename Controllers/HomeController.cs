using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using tarea_1.Models;

namespace tarea_1.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Index(GameJamRegistration model)
    {
        if (ModelState.IsValid)
        {
            if (model.HasPaid)
            {
                ViewBag.Message = "Completado su registro.";
            }
            else
            {
                ViewBag.Message = "Usted aun no ha completado su pago.";
            }
        }
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
