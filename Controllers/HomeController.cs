using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TPFIGUS.Models;

namespace TPFIGUS.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult AbrirSobre()
    {
        ViewBag.Sobre = BD.AbrirSobre();
        return View();
    }

    [HttpPost]
    public IActionResult ConfirmarSobre()
    {
        foreach (Jugador j in BD.SobreActual)
        {
            Figurita f = BD.BuscarFigurita(j.Id);

            if (f == null)
            {
                Figurita nueva = new Figurita();

                nueva.idJugador = j.Id;
                nueva.numero = j.numero;
                nueva.cantidad = 1;

                BD.AgregarFigurita(nueva);
            }
            else
            {
                BD.ActualizarCantidad(j.Id);
            }
        }

        BD.SobreActual.Clear();

        return RedirectToAction("Album");
    }

    public IActionResult Album()
    {
        ViewBag.Album = BD.ObtenerFiguritas();
        return View();
    }

    public IActionResult Repetidas()
    {
        ViewBag.Repetidas = BD.ObtenerRepetidas();
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}