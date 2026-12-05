using Caso2.Domain.Entidades;

namespace Caso2.Infrastructure.Repositories;

public interface ICitaMedicaRepository
{
    Task<List<CitaMedica>> ObtenerTodosAsync();

    Task<List<CitaMedica>> ObtenerFuturasAsync(DateTime fechaReferencia);

    Task<List<CitaMedica>> ObtenerHistorialPorMascotaAsync(int idMascota);

    Task<CitaMedica?> ObtenerPorIdAsync(int idCita);

    Task<bool> ExisteCitaEnMismaFechaHoraAsync(int idMascota, DateTime fechaHora, int? idCitaExcluir = null);

    Task<CitaMedica> CrearAsync(CitaMedica cita);

    Task<bool> ActualizarAsync(CitaMedica cita);

    Task<bool> EliminarAsync(int idCita);
}
