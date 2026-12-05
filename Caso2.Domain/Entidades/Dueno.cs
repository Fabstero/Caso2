namespace Caso2.Domain.Entidades;

public class Dueno
{
    public int IdDueno { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string? FechaRegistro { get; set; }

    public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
}
