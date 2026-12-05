using AutoMapper;
using Caso2.Application.Dtos;
using Caso2.Domain.Entidades;
using Caso2.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Caso2.Application.Services;

public class MascotaServicio : IMascotaServicio
{
    private readonly IMascotaRepository _mascotaRepository;
    private readonly IDuenoRepository _duenoRepository;
    private readonly IMapper _mapper;

    public MascotaServicio(
        IMascotaRepository mascotaRepository,
        IDuenoRepository duenoRepository,
        IMapper mapper)
    {
        _mascotaRepository = mascotaRepository;
        _duenoRepository = duenoRepository;
        _mapper = mapper;
    }

    public async Task<List<MascotaDto>> ObtenerMascotasAsync()
    {
        var mascotas = await _mascotaRepository.ObtenerTodosAsync();
        var conteosCitas = await _mascotaRepository.ObtenerConteoCitasPorMascotaAsync();

        var resultado = _mapper.Map<List<MascotaDto>>(mascotas);
        foreach (var mascota in resultado)
        {
            mascota.CantidadCitas = conteosCitas.GetValueOrDefault(mascota.IdMascota, 0);
        }

        return resultado;
    }

    public async Task<List<MascotaDto>> ObtenerMascotasPorDuenoAsync(int idDueno)
    {
        var mascotas = await _mascotaRepository.ObtenerPorDuenoAsync(idDueno);
        var conteosCitas = await _mascotaRepository.ObtenerConteoCitasPorMascotaAsync();

        var resultado = _mapper.Map<List<MascotaDto>>(mascotas);
        foreach (var mascota in resultado)
        {
            mascota.CantidadCitas = conteosCitas.GetValueOrDefault(mascota.IdMascota, 0);
        }

        return resultado;
    }

    public async Task<MascotaDto?> ObtenerMascotaPorIdAsync(int idMascota)
    {
        var mascota = await _mascotaRepository.ObtenerPorIdAsync(idMascota);
        if (mascota == null)
        {
            return null;
        }

        var conteosCitas = await _mascotaRepository.ObtenerConteoCitasPorMascotaAsync();
        var dto = _mapper.Map<MascotaDto>(mascota);
        dto.CantidadCitas = conteosCitas.GetValueOrDefault(mascota.IdMascota, 0);
        return dto;
    }

    public async Task<Respuesta<MascotaDto>> CrearMascotaAsync(MascotaDto mascotaDto)
    {
        var validacion = ValidarCampos(mascotaDto);
        if (validacion != null)
        {
            return validacion;
        }

        var dueno = await _duenoRepository.ObtenerPorIdAsync(mascotaDto.IdDueno);
        if (dueno == null)
        {
            return new Respuesta<MascotaDto>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "El dueño seleccionado no existe."
            };
        }

        var entidad = new Mascota
        {
            Nombre = mascotaDto.Nombre.Trim(),
            Especie = mascotaDto.Especie.Trim(),
            Edad = mascotaDto.Edad,
            IdDueno = mascotaDto.IdDueno
        };

        try
        {
            var creada = await _mascotaRepository.CrearAsync(entidad);
            var dto = _mapper.Map<MascotaDto>(creada);
            dto.CantidadCitas = 0;

            return new Respuesta<MascotaDto>
            {
                EsCorrecto = true,
                Codigo = 201,
                Mensaje = "Mascota registrada correctamente.",
                Dato = dto
            };
        }
        catch (DbUpdateException)
        {
            return new Respuesta<MascotaDto>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = "No se pudo registrar la mascota debido a un error de integridad en la base de datos."
            };
        }
    }

    public async Task<Respuesta<MascotaDto>> ActualizarMascotaAsync(MascotaDto mascotaDto)
    {
        if (mascotaDto.IdMascota <= 0)
        {
            return new Respuesta<MascotaDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "El identificador de la mascota no es válido."
            };
        }

        var validacion = ValidarCampos(mascotaDto);
        if (validacion != null)
        {
            return validacion;
        }

        var existente = await _mascotaRepository.ObtenerPorIdAsync(mascotaDto.IdMascota);
        if (existente == null)
        {
            return new Respuesta<MascotaDto>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "La mascota solicitada no existe."
            };
        }

        var dueno = await _duenoRepository.ObtenerPorIdAsync(mascotaDto.IdDueno);
        if (dueno == null)
        {
            return new Respuesta<MascotaDto>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "El dueño seleccionado no existe."
            };
        }

        var entidad = new Mascota
        {
            IdMascota = mascotaDto.IdMascota,
            Nombre = mascotaDto.Nombre.Trim(),
            Especie = mascotaDto.Especie.Trim(),
            Edad = mascotaDto.Edad,
            IdDueno = mascotaDto.IdDueno
        };

        try
        {
            await _mascotaRepository.ActualizarAsync(entidad);
            var actualizada = await ObtenerMascotaPorIdAsync(mascotaDto.IdMascota);

            return new Respuesta<MascotaDto>
            {
                EsCorrecto = true,
                Codigo = 200,
                Mensaje = "Mascota actualizada correctamente.",
                Dato = actualizada
            };
        }
        catch (DbUpdateException)
        {
            return new Respuesta<MascotaDto>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = "No se pudo actualizar la mascota debido a un conflicto de datos."
            };
        }
    }

    public async Task<Respuesta<bool>> EliminarMascotaAsync(int idMascota)
    {
        var existente = await _mascotaRepository.ObtenerPorIdAsync(idMascota);
        if (existente == null)
        {
            return new Respuesta<bool>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "La mascota solicitada no existe.",
                Dato = false
            };
        }

        try
        {
            var eliminada = await _mascotaRepository.EliminarAsync(idMascota);
            return new Respuesta<bool>
            {
                EsCorrecto = eliminada,
                Codigo = eliminada ? 200 : 404,
                Mensaje = eliminada ? "Mascota eliminada correctamente." : "No se encontró la mascota a eliminar.",
                Dato = eliminada
            };
        }
        catch (DbUpdateException)
        {
            return new Respuesta<bool>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = "No se pudo eliminar la mascota debido a una restricción en la base de datos.",
                Dato = false
            };
        }
    }

    private static Respuesta<MascotaDto>? ValidarCampos(MascotaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Especie))
        {
            return new Respuesta<MascotaDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "El nombre y la especie de la mascota son obligatorios."
            };
        }

        if (dto.Edad < 0)
        {
            return new Respuesta<MascotaDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "La edad de la mascota no puede ser negativa (debe ser mayor o igual a 0)."
            };
        }

        if (dto.IdDueno <= 0)
        {
            return new Respuesta<MascotaDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe asociar la mascota a un dueño válido."
            };
        }

        return null;
    }
}
