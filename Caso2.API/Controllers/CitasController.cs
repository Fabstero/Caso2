using Caso2.Application.Dtos;
using Caso2.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Caso2.API.Controllers;

[ApiController]
[Route("api/citas")]
public class CitasController : ControllerBase
{
    private readonly ICitaMedicaServicio _citaServicio;

    public CitasController(ICitaMedicaServicio citaServicio)
    {
        _citaServicio = citaServicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<CitaMedicaDto>>> ObtenerCitas()
    {
        return Ok(await _citaServicio.ObtenerCitasAsync());
    }

    [HttpGet("futuras")]
    public async Task<ActionResult<List<CitaMedicaDto>>> ObtenerCitasFuturas()
    {
        return Ok(await _citaServicio.ObtenerCitasFuturasAsync());
    }

    [HttpGet("mascota/{idMascota:int}")]
    public async Task<ActionResult<List<CitaMedicaDto>>> ObtenerHistorialPorMascota(int idMascota)
    {
        return Ok(await _citaServicio.ObtenerHistorialPorMascotaAsync(idMascota));
    }

    [HttpGet("resumen")]
    public async Task<ActionResult<ResumenClinicaDto>> ObtenerResumen()
    {
        return Ok(await _citaServicio.ObtenerResumenAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CitaMedicaDto>> ObtenerCitaPorId(int id)
    {
        var cita = await _citaServicio.ObtenerCitaPorIdAsync(id);
        return cita == null
            ? NotFound(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "Cita médica no encontrada."
            })
            : Ok(cita);
    }

    [HttpPost]
    public async Task<IActionResult> CrearCita([FromBody] CitaMedicaDto? cita)
    {
        if (cita == null)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe enviar los datos de la cita médica."
            });
        }

        var respuesta = await _citaServicio.CrearCitaAsync(cita);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPut]
    public async Task<IActionResult> ActualizarCita([FromBody] CitaMedicaDto? cita)
    {
        if (cita == null)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe enviar los datos de la cita médica."
            });
        }

        var respuesta = await _citaServicio.ActualizarCitaAsync(cita);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarCitaPorId(int id, [FromBody] CitaMedicaDto? cita)
    {
        if (cita == null)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe enviar los datos de la cita médica."
            });
        }

        cita.IdCita = id;
        var respuesta = await _citaServicio.ActualizarCitaAsync(cita);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarCita(int id)
    {
        var respuesta = await _citaServicio.EliminarCitaAsync(id);
        return StatusCode(respuesta.Codigo, respuesta);
    }
}
