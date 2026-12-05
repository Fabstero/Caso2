namespace Caso2.Domain.Entidades;

public class CitaMedica
{
    public int IdCita { get; set; }

    public int IdMascota { get; set; }

    public DateTime FechaHora { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public string? Notas { get; set; }

    public string Estado { get; set; } = "Scheduled";

    public Mascota? Mascota { get; set; }
}
