using System.Text.RegularExpressions;
using AutoMapper;
using Caso2.Application.Dtos;
using Caso2.Domain.Entidades;
using Caso2.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Caso2.Application.Services;

public class DuenoServicio : IDuenoServicio
{
    private static readonly Regex TelefonoRegex = new(@"^\d{4}-?\d{4}$", RegexOptions.Compiled);

    private readonly IDuenoRepository _duenoRepository;
    private readonly IMapper _mapper;

    public DuenoServicio(IDuenoRepository duenoRepository, IMapper mapper)
    {
        _duenoRepository = duenoRepository;
        _mapper = mapper;
    }

    public async Task<List<DuenoDto>> ObtenerDuenosAsync()
    {
        var duenos = await _duenoRepository.ObtenerTodosAsync();
        var conteos = await _duenoRepository.ObtenerConteoMascotasPorDuenoAsync();

        var resultado = _mapper.Map<List<DuenoDto>>(duenos);
        foreach (var dueno in resultado)
        {
            dueno.CantidadMascotas = conteos.GetValueOrDefault(dueno.IdDueno, 0);
        }

        return resultado;
    }

    public async Task<DuenoDto?> ObtenerDuenoPorIdAsync(int idDueno)
    {
        var dueno = await _duenoRepository.ObtenerPorIdAsync(idDueno);
        if (dueno == null)
        {
            return null;
        }

        var conteos = await _duenoRepository.ObtenerConteoMascotasPorDuenoAsync();
        var dto = _mapper.Map<DuenoDto>(dueno);
        dto.CantidadMascotas = conteos.GetValueOrDefault(dueno.IdDueno, 0);
        return dto;
    }

    public async Task<Respuesta<DuenoDto>> CrearDuenoAsync(DuenoDto duenoDto)
    {
        var (error, telefonoNormalizado) = ValidarCampos(duenoDto);
        if (error != null)
        {
            return error;
        }

        var entidad = new Dueno
        {
            Nombre = duenoDto.Nombre.Trim(),
            Telefono = telefonoNormalizado
        };

        try
        {
            var creado = await _duenoRepository.CrearAsync(entidad);
            var dto = _mapper.Map<DuenoDto>(creado);
            dto.CantidadMascotas = 0;

            return new Respuesta<DuenoDto>
            {
                EsCorrecto = true,
                Codigo = 201,
                Mensaje = "Dueño registrado correctamente.",
                Dato = dto
            };
        }
        catch (DbUpdateException)
        {
            return new Respuesta<DuenoDto>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = "No se pudo registrar el dueño debido a un conflicto de integridad en la base de datos."
            };
        }
    }

    public async Task<Respuesta<DuenoDto>> ActualizarDuenoAsync(DuenoDto duenoDto)
    {
        if (duenoDto.IdDueno <= 0)
        {
            return new Respuesta<DuenoDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "El identificador del dueño no es válido."
            };
        }

        var (error, telefonoNormalizado) = ValidarCampos(duenoDto);
        if (error != null)
        {
            return error;
        }

        var existente = await _duenoRepository.ObtenerPorIdAsync(duenoDto.IdDueno);
        if (existente == null)
        {
            return new Respuesta<DuenoDto>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "El dueño solicitado no existe."
            };
        }

        var entidad = new Dueno
        {
            IdDueno = duenoDto.IdDueno,
            Nombre = duenoDto.Nombre.Trim(),
            Telefono = telefonoNormalizado
        };

        try
        {
            await _duenoRepository.ActualizarAsync(entidad);
            var actualizado = await ObtenerDuenoPorIdAsync(duenoDto.IdDueno);

            return new Respuesta<DuenoDto>
            {
                EsCorrecto = true,
                Codigo = 200,
                Mensaje = "Dueño actualizado correctamente.",
                Dato = actualizado
            };
        }
        catch (DbUpdateException)
        {
            return new Respuesta<DuenoDto>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = "No se pudo actualizar el dueño debido a un conflicto de datos."
            };
        }
    }

    public async Task<Respuesta<bool>> EliminarDuenoAsync(int idDueno)
    {
        var existente = await _duenoRepository.ObtenerPorIdAsync(idDueno);
        if (existente == null)
        {
            return new Respuesta<bool>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "El dueño solicitado no existe.",
                Dato = false
            };
        }

        if (await _duenoRepository.TieneMascotasAsync(idDueno))
        {
            return new Respuesta<bool>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = "No se puede eliminar este dueño porque todavía tiene mascotas registradas.",
                Dato = false
            };
        }

        try
        {
            var eliminado = await _duenoRepository.EliminarAsync(idDueno);
            return new Respuesta<bool>
            {
                EsCorrecto = eliminado,
                Codigo = eliminado ? 200 : 404,
                Mensaje = eliminado ? "Dueño eliminado correctamente." : "No se encontró el dueño a eliminar.",
                Dato = eliminado
            };
        }
        catch (DbUpdateException)
        {
            return new Respuesta<bool>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = "No se puede eliminar el dueño porque tiene mascotas asociadas.",
                Dato = false
            };
        }
    }

    private static (Respuesta<DuenoDto>? Error, string TelefonoNormalizado) ValidarCampos(DuenoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Telefono))
        {
            return (new Respuesta<DuenoDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "El nombre y el número telefónico del dueño son obligatorios."
            }, string.Empty);
        }

        var telefonoLimpio = dto.Telefono.Trim();
        if (!TelefonoRegex.IsMatch(telefonoLimpio))
        {
            return (new Respuesta<DuenoDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "El teléfono del dueño debe tener un formato válido de 8 dígitos (ej. 88881234 o 8888-1234)."
            }, string.Empty);
        }

        return (null, telefonoLimpio.Replace("-", string.Empty));
    }
}
