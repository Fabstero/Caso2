using Caso2.Application.Dtos;
using Caso2.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Caso2.Controllers;

public class CitaController : Controller
{
    private readonly ICitaMedicaServicio _citaServicio;

    public CitaController(ICitaMedicaServicio citaServicio)
    {
        _citaServicio = citaServicio;
    }

    public IActionResult Index(int? idMascota = null)
    {
        ViewBag.IdMascotaHistorial = idMascota;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerCitas()
    {
        var citas = await _citaServicio.ObtenerCitasAsync();
        return Json(citas);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerFuturas()
    {
        var citas = await _citaServicio.ObtenerCitasFuturasAsync();
        return Json(citas);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerHistorialPorMascota(int id)
    {
        var historial = await _citaServicio.ObtenerHistorialPorMascotaAsync(id);
        return Json(historial);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerCitaPorId(int id)
    {
        var cita = await _citaServicio.ObtenerCitaPorIdAsync(id);
        if (cita == null)
        {
            return NotFound(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "Cita médica no encontrada."
            });
        }

        return Json(cita);
    }

    [HttpPost]
    public async Task<IActionResult> CrearCita([FromBody] CitaMedicaDto? cita)
    {
        if (cita == null || !ModelState.IsValid)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = ObtenerPrimerError()
            });
        }

        var respuesta = await _citaServicio.CrearCitaAsync(cita);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPost]
    [HttpPut]
    public async Task<IActionResult> ActualizarCita([FromBody] CitaMedicaDto? cita)
    {
        if (cita == null || !ModelState.IsValid)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = ObtenerPrimerError()
            });
        }

        var respuesta = await _citaServicio.ActualizarCitaAsync(cita);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPost]
    [HttpDelete]
    public async Task<IActionResult> EliminarCita(int id)
    {
        var respuesta = await _citaServicio.EliminarCitaAsync(id);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    private string ObtenerPrimerError()
    {
        return ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m))
            ?? "Revise los datos del formulario.";
    }
}
