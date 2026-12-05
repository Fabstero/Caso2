using Caso2.Application.Dtos;
using Caso2.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Caso2.Controllers;

public class MascotaController : Controller
{
    private readonly IMascotaServicio _mascotaServicio;

    public MascotaController(IMascotaServicio mascotaServicio)
    {
        _mascotaServicio = mascotaServicio;
    }

    public IActionResult Index(int? idDueno = null)
    {
        ViewBag.IdDuenoFiltro = idDueno;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerMascotas(int? idDueno = null)
    {
        var mascotas = idDueno.HasValue && idDueno.Value > 0
            ? await _mascotaServicio.ObtenerMascotasPorDuenoAsync(idDueno.Value)
            : await _mascotaServicio.ObtenerMascotasAsync();

        return Json(mascotas);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerPorDueno(int id)
    {
        var mascotas = await _mascotaServicio.ObtenerMascotasPorDuenoAsync(id);
        return Json(mascotas);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerMascotaPorId(int id)
    {
        var mascota = await _mascotaServicio.ObtenerMascotaPorIdAsync(id);
        if (mascota == null)
        {
            return NotFound(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "Mascota no encontrada."
            });
        }

        return Json(mascota);
    }

    [HttpPost]
    public async Task<IActionResult> CrearMascota([FromBody] MascotaDto? mascota)
    {
        if (mascota == null || !ModelState.IsValid)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = ObtenerPrimerError()
            });
        }

        var respuesta = await _mascotaServicio.CrearMascotaAsync(mascota);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPost]
    [HttpPut]
    public async Task<IActionResult> ActualizarMascota([FromBody] MascotaDto? mascota)
    {
        if (mascota == null || !ModelState.IsValid)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = ObtenerPrimerError()
            });
        }

        var respuesta = await _mascotaServicio.ActualizarMascotaAsync(mascota);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPost]
    [HttpDelete]
    public async Task<IActionResult> EliminarMascota(int id)
    {
        var respuesta = await _mascotaServicio.EliminarMascotaAsync(id);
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
