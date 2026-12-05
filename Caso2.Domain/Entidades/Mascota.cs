namespace Caso2.Domain.Entidades;

public class Mascota
{
    public int IdMascota { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Especie { get; set; } = string.Empty;

    public int Edad { get; set; }

    public int IdDueno { get; set; }

    public Dueno? Dueno { get; set; }

    public ICollection<CitaMedica> CitasMedicas { get; set; } = new List<CitaMedica>();
}
