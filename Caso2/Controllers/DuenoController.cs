using Caso2.Application.Dtos;
using Caso2.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Caso2.Controllers;

public class DuenoController : Controller
{
    private readonly IDuenoServicio _duenoServicio;

    public DuenoController(IDuenoServicio duenoServicio)
    {
        _duenoServicio = duenoServicio;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerDuenos()
    {
        var duenos = await _duenoServicio.ObtenerDuenosAsync();
        return Json(duenos);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerDuenoPorId(int id)
    {
        var dueno = await _duenoServicio.ObtenerDuenoPorIdAsync(id);
        if (dueno == null)
        {
            return NotFound(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "Dueño no encontrado."
            });
        }

        return Json(dueno);
    }

    [HttpPost]
    public async Task<IActionResult> CrearDueno([FromBody] DuenoDto? dueno)
    {
        if (dueno == null || !ModelState.IsValid)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = ObtenerPrimerError()
            });
        }

        var respuesta = await _duenoServicio.CrearDuenoAsync(dueno);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPost]
    [HttpPut]
    public async Task<IActionResult> ActualizarDueno([FromBody] DuenoDto? dueno)
    {
        if (dueno == null || !ModelState.IsValid)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = ObtenerPrimerError()
            });
        }

        var respuesta = await _duenoServicio.ActualizarDuenoAsync(dueno);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPost]
    [HttpDelete]
    public async Task<IActionResult> EliminarDueno(int id)
    {
        var respuesta = await _duenoServicio.EliminarDuenoAsync(id);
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
