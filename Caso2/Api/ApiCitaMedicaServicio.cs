using Caso2.Application.Dtos;
using Caso2.Application.Services;

namespace Caso2.Api;

public sealed class ApiCitaMedicaServicio : ApiClientBase, ICitaMedicaServicio
{
    public ApiCitaMedicaServicio(HttpClient httpClient)
        : base(httpClient)
    {
    }

    public Task<List<CitaMedicaDto>> ObtenerCitasAsync()
    {
        return GetRequiredAsync<List<CitaMedicaDto>>("api/citas");
    }

    public Task<List<CitaMedicaDto>> ObtenerCitasFuturasAsync()
    {
        return GetRequiredAsync<List<CitaMedicaDto>>("api/citas/futuras");
    }

    public Task<List<CitaMedicaDto>> ObtenerHistorialPorMascotaAsync(int idMascota)
    {
        return GetRequiredAsync<List<CitaMedicaDto>>($"api/citas/mascota/{idMascota}");
    }

    public Task<CitaMedicaDto?> ObtenerCitaPorIdAsync(int idCita)
    {
        return GetOptionalAsync<CitaMedicaDto>($"api/citas/{idCita}");
    }

    public Task<ResumenClinicaDto> ObtenerResumenAsync()
    {
        return GetRequiredAsync<ResumenClinicaDto>("api/citas/resumen");
    }

    public Task<Respuesta<CitaMedicaDto>> CrearCitaAsync(CitaMedicaDto citaDto)
    {
        return SendAsync<CitaMedicaDto>(HttpMethod.Post, "api/citas", citaDto);
    }

    public Task<Respuesta<CitaMedicaDto>> ActualizarCitaAsync(CitaMedicaDto citaDto)
    {
        return SendAsync<CitaMedicaDto>(HttpMethod.Put, "api/citas", citaDto);
    }

    public Task<Respuesta<bool>> EliminarCitaAsync(int idCita)
    {
        return SendAsync<bool>(HttpMethod.Delete, $"api/citas/{idCita}");
    }
}
