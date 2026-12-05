namespace Caso2.Application.Dtos;

public class ResumenClinicaDto
{
    public int TotalDuenos { get; set; }

    public int TotalMascotas { get; set; }

    public int TotalCitas { get; set; }

    public int CitasFuturas { get; set; }

    public int CitasHoy { get; set; }

    public List<CitaMedicaDto> ProximasCitas { get; set; } = new();
}
