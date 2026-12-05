using Caso2.Application.Dtos;

namespace Caso2.Application.Services;

public interface IDuenoServicio
{
    Task<List<DuenoDto>> ObtenerDuenosAsync();

    Task<DuenoDto?> ObtenerDuenoPorIdAsync(int idDueno);

    Task<Respuesta<DuenoDto>> CrearDuenoAsync(DuenoDto duenoDto);

    Task<Respuesta<DuenoDto>> ActualizarDuenoAsync(DuenoDto duenoDto);

    Task<Respuesta<bool>> EliminarDuenoAsync(int idDueno);
}
