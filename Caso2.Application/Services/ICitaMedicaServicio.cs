using Caso2.Application.Dtos;

namespace Caso2.Application.Services;

public interface ICitaMedicaServicio
{
    Task<List<CitaMedicaDto>> ObtenerCitasAsync();

    Task<List<CitaMedicaDto>> ObtenerCitasFuturasAsync();

    Task<List<CitaMedicaDto>> ObtenerHistorialPorMascotaAsync(int idMascota);

    Task<CitaMedicaDto?> ObtenerCitaPorIdAsync(int idCita);

    Task<ResumenClinicaDto> ObtenerResumenAsync();

    Task<Respuesta<CitaMedicaDto>> CrearCitaAsync(CitaMedicaDto citaDto);

    Task<Respuesta<CitaMedicaDto>> ActualizarCitaAsync(CitaMedicaDto citaDto);

    Task<Respuesta<bool>> EliminarCitaAsync(int idCita);
}
