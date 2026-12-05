using System.ComponentModel.DataAnnotations;

namespace Caso2.Application.Dtos;

public class CitaMedicaDto
{
    public int IdCita { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una mascota válida.")]
    public int IdMascota { get; set; }

    [Required(ErrorMessage = "La fecha y hora de la cita son obligatorias.")]
    public DateTime FechaHora { get; set; }

    [Required(ErrorMessage = "El motivo de la cita es obligatorio.")]
    [StringLength(300, ErrorMessage = "El motivo no puede superar los 300 caracteres.")]
    public string Motivo { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Las notas no pueden superar los 500 caracteres.")]
    public string? Notas { get; set; }

    [StringLength(20)]
    public string Estado { get; set; } = "Scheduled";

    public string NombreMascota { get; set; } = string.Empty;

    public string EspecieMascota { get; set; } = string.Empty;

    public int IdDueno { get; set; }

    public string NombreDueno { get; set; } = string.Empty;

    public string TelefonoDueno { get; set; } = string.Empty;

    public bool EsFutura { get; set; }
}
