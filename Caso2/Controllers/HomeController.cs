using System.Diagnostics;
using Caso2.Application.Dtos;
using Caso2.Application.Services;
using Caso2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Caso2.Controllers;

public class HomeController : Controller
{
    private readonly ICitaMedicaServicio _citaServicio;

    public HomeController(ICitaMedicaServicio citaServicio)
    {
        _citaServicio = citaServicio;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var resumen = await _citaServicio.ObtenerResumenAsync();
            return View(resumen);
        }
        catch (HttpRequestException)
        {
            ViewBag.ApiError = "No se pudo conectar con la API REST (Caso2.API). Asegúrese de que esté en ejecución.";
            return View(new ResumenClinicaDto());
        }
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerResumen()
    {
        var resumen = await _citaServicio.ObtenerResumenAsync();
        return Json(resumen);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
