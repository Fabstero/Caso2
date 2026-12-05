using Caso2.Application.Dtos;
using Caso2.Application.Services;

namespace Caso2.Api;

public sealed class ApiDuenoServicio : ApiClientBase, IDuenoServicio
{
    public ApiDuenoServicio(HttpClient httpClient)
        : base(httpClient)
    {
    }

    public Task<List<DuenoDto>> ObtenerDuenosAsync()
    {
        return GetRequiredAsync<List<DuenoDto>>("api/duenos");
    }

    public Task<DuenoDto?> ObtenerDuenoPorIdAsync(int idDueno)
    {
        return GetOptionalAsync<DuenoDto>($"api/duenos/{idDueno}");
    }

    public Task<Respuesta<DuenoDto>> CrearDuenoAsync(DuenoDto duenoDto)
    {
        return SendAsync<DuenoDto>(HttpMethod.Post, "api/duenos", duenoDto);
    }

    public Task<Respuesta<DuenoDto>> ActualizarDuenoAsync(DuenoDto duenoDto)
    {
        return SendAsync<DuenoDto>(HttpMethod.Put, "api/duenos", duenoDto);
    }

    public Task<Respuesta<bool>> EliminarDuenoAsync(int idDueno)
    {
        return SendAsync<bool>(HttpMethod.Delete, $"api/duenos/{idDueno}");
    }
}
