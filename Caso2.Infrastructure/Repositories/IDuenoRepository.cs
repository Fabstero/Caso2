using Caso2.Domain.Entidades;

namespace Caso2.Infrastructure.Repositories;

public interface IDuenoRepository
{
    Task<List<Dueno>> ObtenerTodosAsync();

    Task<Dueno?> ObtenerPorIdAsync(int idDueno);

    Task<bool> TieneMascotasAsync(int idDueno);

    Task<Dictionary<int, int>> ObtenerConteoMascotasPorDuenoAsync();

    Task<Dueno> CrearAsync(Dueno dueno);

    Task<bool> ActualizarAsync(Dueno dueno);

    Task<bool> EliminarAsync(int idDueno);
}
