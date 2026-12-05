using System.ComponentModel.DataAnnotations;

namespace Caso2.Application.Dtos;

public class DuenoDto
{
    public int IdDueno { get; set; }

    [Required(ErrorMessage = "El nombre del dueño es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número telefónico es obligatorio.")]
    [RegularExpression(@"^\d{4}-?\d{4}$", ErrorMessage = "El teléfono debe tener un formato válido de 8 dígitos (ej. 88881234 o 8888-1234).")]
    public string Telefono { get; set; } = string.Empty;

    public string FechaRegistro { get; set; } = string.Empty;

    public int CantidadMascotas { get; set; }
}
