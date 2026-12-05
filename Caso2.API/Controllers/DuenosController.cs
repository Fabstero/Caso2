using Caso2.Application.Dtos;
using Caso2.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Caso2.API.Controllers;

[ApiController]
[Route("api/duenos")]
public class DuenosController : ControllerBase
{
    private readonly IDuenoServicio _duenoServicio;
    private readonly IMascotaServicio _mascotaServicio;

    public DuenosController(IDuenoServicio duenoServicio, IMascotaServicio mascotaServicio)
    {
        _duenoServicio = duenoServicio;
        _mascotaServicio = mascotaServicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<DuenoDto>>> ObtenerDuenos()
    {
        return Ok(await _duenoServicio.ObtenerDuenosAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DuenoDto>> ObtenerDuenoPorId(int id)
    {
        var dueno = await _duenoServicio.ObtenerDuenoPorIdAsync(id);
        return dueno == null
            ? NotFound(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "Dueño no encontrado."
            })
            : Ok(dueno);
    }

    [HttpGet("{id:int}/mascotas")]
    public async Task<ActionResult<List<MascotaDto>>> ObtenerMascotasDeDueno(int id)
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

        return Ok(await _mascotaServicio.ObtenerMascotasPorDuenoAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> CrearDueno([FromBody] DuenoDto? dueno)
    {
        if (dueno == null)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe enviar los datos del dueño."
            });
        }

        var respuesta = await _duenoServicio.CrearDuenoAsync(dueno);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPut]
    public async Task<IActionResult> ActualizarDueno([FromBody] DuenoDto? dueno)
    {
        if (dueno == null)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe enviar los datos del dueño."
            });
        }

        var respuesta = await _duenoServicio.ActualizarDuenoAsync(dueno);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarDuenoPorId(int id, [FromBody] DuenoDto? dueno)
    {
        if (dueno == null)
        {
            return BadRequest(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe enviar los datos del dueño."
            });
        }

        dueno.IdDueno = id;
        var respuesta = await _duenoServicio.ActualizarDuenoAsync(dueno);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarDueno(int id)
    {
        var respuesta = await _duenoServicio.EliminarDuenoAsync(id);
        return StatusCode(respuesta.Codigo, respuesta);
    }
}
