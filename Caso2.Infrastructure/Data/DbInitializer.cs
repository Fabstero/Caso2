using Caso2.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Caso2.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InicializarAsync(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();
        await context.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = ON;");

        if (!await context.Duenos.AnyAsync())
        {
            var duenosIniciales = new List<Dueno>
            {
                new()
                {
                    Nombre = "Sofía Brenes Mora",
                    Telefono = "88421930"
                },
                new()
                {
                    Nombre = "Carlos Jiménez Rojas",
                    Telefono = "70156482"
                }
            };

            await context.Duenos.AddRangeAsync(duenosIniciales);
            await context.SaveChangesAsync();

            var mascotasIniciales = new List<Mascota>
            {
                new()
                {
                    Nombre = "Luna",
                    Especie = "Perro",
                    Edad = 4,
                    IdDueno = duenosIniciales[0].IdDueno
                },
                new()
                {
                    Nombre = "Milo",
                    Especie = "Gato",
                    Edad = 2,
                    IdDueno = duenosIniciales[0].IdDueno
                },
                new()
                {
                    Nombre = "Rocky",
                    Especie = "Perro",
                    Edad = 7,
                    IdDueno = duenosIniciales[1].IdDueno
                }
            };

            await context.Mascotas.AddRangeAsync(mascotasIniciales);
            await context.SaveChangesAsync();

            var baseHoy = DateTime.Today;
            var citasIniciales = new List<CitaMedica>
            {
                new()
                {
                    IdMascota = mascotasIniciales[0].IdMascota,
                    FechaHora = baseHoy.AddDays(-25).AddHours(9),
                    Motivo = "Vacunación anual",
                    Notas = "Refuerzo aplicado sin reacciones",
                    Estado = "Completed"
                },
                new()
                {
                    IdMascota = mascotasIniciales[0].IdMascota,
                    FechaHora = baseHoy.AddDays(10).AddHours(10).AddMinutes(30),
                    Motivo = "Control general y desparasitación",
                    Estado = "Scheduled"
                },
                new()
                {
                    IdMascota = mascotasIniciales[2].IdMascota,
                    FechaHora = baseHoy.AddDays(13).AddHours(14),
                    Motivo = "Revisión dental",
                    Estado = "Scheduled"
                }
            };

            await context.CitasMedicas.AddRangeAsync(citasIniciales);
            await context.SaveChangesAsync();
        }
    }
}
