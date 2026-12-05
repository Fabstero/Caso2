using Caso2.Application.Dtos;
using Caso2.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Caso2.API.Controllers;

[ApiController]
[Route("api/mascotas")]
public class MascotasController : ControllerBase
{
    private readonly IMascotaServicio _mascotaServicio;
    private readonly ICitaMedicaServicio _citaServicio;

    public MascotasController(IMascotaServicio mascotaServicio, ICitaMedicaServicio citaServicio)
    {
        _mascotaServicio = mascotaServicio;
        _citaServicio = citaServicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<MascotaDto>>> ObtenerMascotas()
    {
        return Ok(await _mascotaServicio.ObtenerMascotasAsync());
    }

    [HttpGet("dueno/{idDueno:int}")]
    public async Task<ActionResult<List<MascotaDto>>> ObtenerMascotasPorDueno(int idDueno)
    {
        return Ok(await _mascotaServicio.ObtenerMascotasPorDuenoAsync(idDueno));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MascotaDto>> ObtenerMascotaPorId(int id)
    {
        var mascota = await _mascotaServicio.ObtenerMascotaPorIdAsync(id);
        return mascota == null
            ? NotFound(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "Mascota no encontrada."
            })
            : Ok(mascota);
    }

    [HttpGet("{id:int}/citas")]
    public async Task<ActionResult<List<CitaMedicaDto>>> ObtenerHistorialDeMascota(int id)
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

        return Ok(await _citaServicio.ObtenerHistorialPorMascotaAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> CrearMascota([FromBody] MascotaDto? mascota)
    {
        if (mascota == null)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe enviar los datos de la mascota."
            });
        }

        var respuesta = await _mascotaServicio.CrearMascotaAsync(mascota);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPut]
    public async Task<IActionResult> ActualizarMascota([FromBody] MascotaDto? mascota)
    {
        if (mascota == null)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe enviar los datos de la mascota."
            });
        }

        var respuesta = await _mascotaServicio.ActualizarMascotaAsync(mascota);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarMascotaPorId(int id, [FromBody] MascotaDto? mascota)
    {
        if (mascota == null)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe enviar los datos de la mascota."
            });
        }

        mascota.IdMascota = id;
        var respuesta = await _mascotaServicio.ActualizarMascotaAsync(mascota);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarMascota(int id)
    {
        var respuesta = await _mascotaServicio.EliminarMascotaAsync(id);
        return StatusCode(respuesta.Codigo, respuesta);
    }
}
