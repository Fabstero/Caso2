using AutoMapper;
using Caso2.Application.Dtos;
using Caso2.Domain.Entidades;
using Caso2.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Caso2.Application.Services;

public class CitaMedicaServicio : ICitaMedicaServicio
{
    private static readonly HashSet<string> EstadosValidos = new(StringComparer.Ordinal)
    {
        "Scheduled",
        "Completed",
        "Cancelled"
    };

    private readonly ICitaMedicaRepository _citaRepository;
    private readonly IMascotaRepository _mascotaRepository;
    private readonly IDuenoRepository _duenoRepository;
    private readonly IMapper _mapper;

    public CitaMedicaServicio(
        ICitaMedicaRepository citaRepository,
        IMascotaRepository mascotaRepository,
        IDuenoRepository duenoRepository,
        IMapper mapper)
    {
        _citaRepository = citaRepository;
        _mascotaRepository = mascotaRepository;
        _duenoRepository = duenoRepository;
        _mapper = mapper;
    }

    public async Task<List<CitaMedicaDto>> ObtenerCitasAsync()
    {
        var citas = await _citaRepository.ObtenerTodosAsync();
        return _mapper.Map<List<CitaMedicaDto>>(citas);
    }

    public async Task<List<CitaMedicaDto>> ObtenerCitasFuturasAsync()
    {
        var citasFuturas = await _citaRepository.ObtenerFuturasAsync(DateTime.Now);
        return _mapper.Map<List<CitaMedicaDto>>(citasFuturas);
    }

    public async Task<List<CitaMedicaDto>> ObtenerHistorialPorMascotaAsync(int idMascota)
    {
        var historial = await _citaRepository.ObtenerHistorialPorMascotaAsync(idMascota);
        return _mapper.Map<List<CitaMedicaDto>>(historial);
    }

    public async Task<CitaMedicaDto?> ObtenerCitaPorIdAsync(int idCita)
    {
        var cita = await _citaRepository.ObtenerPorIdAsync(idCita);
        return cita == null ? null : _mapper.Map<CitaMedicaDto>(cita);
    }

    public async Task<ResumenClinicaDto> ObtenerResumenAsync()
    {
        var duenos = await _duenoRepository.ObtenerTodosAsync();
        var mascotas = await _mascotaRepository.ObtenerTodosAsync();
        var citas = await _citaRepository.ObtenerTodosAsync();

        var ahora = DateTime.Now;
        var hoy = DateTime.Today;
        var futuras = citas
            .Where(c => c.FechaHora >= ahora && string.Equals(c.Estado, "Scheduled", StringComparison.Ordinal))
            .OrderBy(c => c.FechaHora)
            .ToList();

        return new ResumenClinicaDto
        {
            TotalDuenos = duenos.Count,
            TotalMascotas = mascotas.Count,
            TotalCitas = citas.Count,
            CitasFuturas = futuras.Count,
            CitasHoy = citas.Count(c => c.FechaHora.Date == hoy && string.Equals(c.Estado, "Scheduled", StringComparison.Ordinal)),
            ProximasCitas = _mapper.Map<List<CitaMedicaDto>>(futuras.Take(5).ToList())
        };
    }

    public async Task<Respuesta<CitaMedicaDto>> CrearCitaAsync(CitaMedicaDto citaDto)
    {
        var (error, fechaNormalizada, estadoNormalizado) = ValidarCampos(citaDto);
        if (error != null)
        {
            return error;
        }

        var mascota = await _mascotaRepository.ObtenerPorIdAsync(citaDto.IdMascota);
        if (mascota == null)
        {
            return new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "La mascota seleccionada no existe."
            };
        }

        if (await _citaRepository.ExisteCitaEnMismaFechaHoraAsync(citaDto.IdMascota, fechaNormalizada))
        {
            return new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = $"La mascota '{mascota.Nombre}' ya tiene una cita programada para el {fechaNormalizada:dd/MM/yyyy HH:mm}."
            };
        }

        var entidad = new CitaMedica
        {
            IdMascota = citaDto.IdMascota,
            FechaHora = fechaNormalizada,
            Motivo = citaDto.Motivo.Trim(),
            Notas = string.IsNullOrWhiteSpace(citaDto.Notas) ? null : citaDto.Notas.Trim(),
            Estado = estadoNormalizado
        };

        try
        {
            var creada = await _citaRepository.CrearAsync(entidad);
            return new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = true,
                Codigo = 201,
                Mensaje = "Cita médica agendada correctamente.",
                Dato = _mapper.Map<CitaMedicaDto>(creada)
            };
        }
        catch (DbUpdateException)
        {
            return new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = "No se puede agendar la cita porque ya existe otra cita para la misma mascota en la misma fecha y hora."
            };
        }
    }

    public async Task<Respuesta<CitaMedicaDto>> ActualizarCitaAsync(CitaMedicaDto citaDto)
    {
        if (citaDto.IdCita <= 0)
        {
            return new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "El identificador de la cita no es válido."
            };
        }

        var (error, fechaNormalizada, estadoNormalizado) = ValidarCampos(citaDto);
        if (error != null)
        {
            return error;
        }

        var existente = await _citaRepository.ObtenerPorIdAsync(citaDto.IdCita);
        if (existente == null)
        {
            return new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "La cita solicitada no existe."
            };
        }

        if (string.Equals(existente.Estado, "Completed", StringComparison.Ordinal) &&
            string.Equals(estadoNormalizado, "Scheduled", StringComparison.Ordinal))
        {
            return new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = "Una cita que ya fue marcada como completada no puede volver a estado 'Programada'."
            };
        }

        var mascota = await _mascotaRepository.ObtenerPorIdAsync(citaDto.IdMascota);
        if (mascota == null)
        {
            return new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "La mascota seleccionada no existe."
            };
        }

        if (await _citaRepository.ExisteCitaEnMismaFechaHoraAsync(citaDto.IdMascota, fechaNormalizada, citaDto.IdCita))
        {
            return new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = $"La mascota '{mascota.Nombre}' ya tiene otra cita registrada para el {fechaNormalizada:dd/MM/yyyy HH:mm}."
            };
        }

        var entidad = new CitaMedica
        {
            IdCita = citaDto.IdCita,
            IdMascota = citaDto.IdMascota,
            FechaHora = fechaNormalizada,
            Motivo = citaDto.Motivo.Trim(),
            Notas = string.IsNullOrWhiteSpace(citaDto.Notas) ? null : citaDto.Notas.Trim(),
            Estado = estadoNormalizado
        };

        try
        {
            await _citaRepository.ActualizarAsync(entidad);
            var actualizada = await ObtenerCitaPorIdAsync(citaDto.IdCita);

            return new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = true,
                Codigo = 200,
                Mensaje = "Cita médica actualizada correctamente.",
                Dato = actualizada
            };
        }
        catch (DbUpdateException)
        {
            return new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 409,
                Mensaje = "No se puede actualizar la cita porque ya existe otra cita para la misma mascota en la misma fecha y hora."
            };
        }
    }

    public async Task<Respuesta<bool>> EliminarCitaAsync(int idCita)
    {
        var existente = await _citaRepository.ObtenerPorIdAsync(idCita);
        if (existente == null)
        {
            return new Respuesta<bool>
            {
                EsCorrecto = false,
                Codigo = 404,
                Mensaje = "La cita solicitada no existe.",
                Dato = false
            };
        }

        var eliminada = await _citaRepository.EliminarAsync(idCita);
        return new Respuesta<bool>
        {
            EsCorrecto = eliminada,
            Codigo = eliminada ? 200 : 404,
            Mensaje = eliminada ? "Cita médica eliminada correctamente." : "No se encontró la cita a eliminar.",
            Dato = eliminada
        };
    }

    private static (Respuesta<CitaMedicaDto>? Error, DateTime FechaNormalizada, string EstadoNormalizado) ValidarCampos(CitaMedicaDto dto)
    {
        if (dto.IdMascota <= 0)
        {
            return (new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe seleccionar una mascota válida para la cita."
            }, default, "Scheduled");
        }

        if (dto.FechaHora == default || dto.FechaHora.Year < 2000 || dto.FechaHora.Year > 2100)
        {
            return (new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "Debe indicar una fecha y hora válida para la cita."
            }, default, "Scheduled");
        }

        if (string.IsNullOrWhiteSpace(dto.Motivo))
        {
            return (new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "El motivo de la cita es obligatorio."
            }, default, "Scheduled");
        }

        var estado = string.IsNullOrWhiteSpace(dto.Estado) ? "Scheduled" : dto.Estado.Trim();
        if (!EstadosValidos.Contains(estado))
        {
            return (new Respuesta<CitaMedicaDto>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = "El estado de la cita debe ser 'Scheduled', 'Completed' o 'Cancelled'."
            }, default, "Scheduled");
        }

        var fechaNormalizada = new DateTime(
            dto.FechaHora.Year,
            dto.FechaHora.Month,
            dto.FechaHora.Day,
            dto.FechaHora.Hour,
            dto.FechaHora.Minute,
            0,
            DateTimeKind.Unspecified);

        return (null, fechaNormalizada, estado);
    }
}
