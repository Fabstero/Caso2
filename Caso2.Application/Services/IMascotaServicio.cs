using Caso2.Application.Dtos;

namespace Caso2.Application.Services;

public interface IMascotaServicio
{
    Task<List<MascotaDto>> ObtenerMascotasAsync();

    Task<List<MascotaDto>> ObtenerMascotasPorDuenoAsync(int idDueno);

    Task<MascotaDto?> ObtenerMascotaPorIdAsync(int idMascota);

    Task<Respuesta<MascotaDto>> CrearMascotaAsync(MascotaDto mascotaDto);

    Task<Respuesta<MascotaDto>> ActualizarMascotaAsync(MascotaDto mascotaDto);

    Task<Respuesta<bool>> EliminarMascotaAsync(int idMascota);
}
