using System.ComponentModel.DataAnnotations;

namespace Caso2.Application.Dtos;

public class MascotaDto
{
    public int IdMascota { get; set; }

    [Required(ErrorMessage = "El nombre de la mascota es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre de la mascota no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La especie de la mascota es obligatoria.")]
    [StringLength(60, ErrorMessage = "La especie no puede superar los 60 caracteres.")]
    public string Especie { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "La edad de la mascota debe ser un número mayor o igual a 0.")]
    public int Edad { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un dueño válido.")]
    public int IdDueno { get; set; }

    public string NombreDueno { get; set; } = string.Empty;

    public string TelefonoDueno { get; set; } = string.Empty;

    public int CantidadCitas { get; set; }
}
