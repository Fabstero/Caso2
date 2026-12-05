using Caso2.Application.Dtos;
using Caso2.Application.Services;

namespace Caso2.Api;

public sealed class ApiMascotaServicio : ApiClientBase, IMascotaServicio
{
    public ApiMascotaServicio(HttpClient httpClient)
        : base(httpClient)
    {
    }

    public Task<List<MascotaDto>> ObtenerMascotasAsync()
    {
        return GetRequiredAsync<List<MascotaDto>>("api/mascotas");
    }

    public Task<List<MascotaDto>> ObtenerMascotasPorDuenoAsync(int idDueno)
    {
        return GetRequiredAsync<List<MascotaDto>>($"api/mascotas/dueno/{idDueno}");
    }

    public Task<MascotaDto?> ObtenerMascotaPorIdAsync(int idMascota)
    {
        return GetOptionalAsync<MascotaDto>($"api/mascotas/{idMascota}");
    }

    public Task<Respuesta<MascotaDto>> CrearMascotaAsync(MascotaDto mascotaDto)
    {
        return SendAsync<MascotaDto>(HttpMethod.Post, "api/mascotas", mascotaDto);
    }

    public Task<Respuesta<MascotaDto>> ActualizarMascotaAsync(MascotaDto mascotaDto)
    {
        return SendAsync<MascotaDto>(HttpMethod.Put, "api/mascotas", mascotaDto);
    }

    public Task<Respuesta<bool>> EliminarMascotaAsync(int idMascota)
    {
        return SendAsync<bool>(HttpMethod.Delete, $"api/mascotas/{idMascota}");
    }
}
