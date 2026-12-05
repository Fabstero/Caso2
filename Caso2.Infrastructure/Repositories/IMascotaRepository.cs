using Caso2.Domain.Entidades;

namespace Caso2.Infrastructure.Repositories;

public interface IMascotaRepository
{
    Task<List<Mascota>> ObtenerTodosAsync();

    Task<List<Mascota>> ObtenerPorDuenoAsync(int idDueno);

    Task<Mascota?> ObtenerPorIdAsync(int idMascota);

    Task<Dictionary<int, int>> ObtenerConteoCitasPorMascotaAsync();

    Task<Mascota> CrearAsync(Mascota mascota);

    Task<bool> ActualizarAsync(Mascota mascota);

    Task<bool> EliminarAsync(int idMascota);
}
