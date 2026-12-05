using Caso2.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Caso2.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InicializarAsync(ApplicationDbContext context)
    {
        var migraciones = context.Database.GetMigrations();
        if (migraciones.Any())
        {
            await context.Database.MigrateAsync();
        }
        else
        {
            await context.Database.EnsureCreatedAsync();
        }

        if (!await context.Duenos.AnyAsync())
        {
            var duenosIniciales = new List<Dueno>
            {
                new()
                {
                    Nombre = "Carlos Rodríguez Mora",
                    Telefono = "88112233"
                },
                new()
                {
                    Nombre = "María Fernanda Solano",
                    Telefono = "87223344"
                },
                new()
                {
                    Nombre = "Andrés Jiménez Castro",
                    Telefono = "86334455"
                },
                new()
                {
                    Nombre = "Sofía Vargas Brenes",
                    Telefono = "85445566"
                }
            };

            await context.Duenos.AddRangeAsync(duenosIniciales);
            await context.SaveChangesAsync();

            var mascotasIniciales = new List<Mascota>
            {
                new()
                {
                    Nombre = "Max",
                    Especie = "Perro",
                    Edad = 4,
                    IdDueno = duenosIniciales[0].IdDueno
                },
                new()
                {
                    Nombre = "Luna",
                    Especie = "Gato",
                    Edad = 2,
                    IdDueno = duenosIniciales[0].IdDueno
                },
                new()
                {
                    Nombre = "Rocky",
                    Especie = "Perro",
                    Edad = 6,
                    IdDueno = duenosIniciales[1].IdDueno
                },
                new()
                {
                    Nombre = "Kiwi",
                    Especie = "Ave",
                    Edad = 1,
                    IdDueno = duenosIniciales[2].IdDueno
                },
                new()
                {
                    Nombre = "Nala",
                    Especie = "Gato",
                    Edad = 3,
                    IdDueno = duenosIniciales[3].IdDueno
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
                    FechaHora = baseHoy.AddDays(-15).AddHours(9),
                    Motivo = "Vacunación anual múltiple y desparasitación"
                },
                new()
                {
                    IdMascota = mascotasIniciales[2].IdMascota,
                    FechaHora = baseHoy.AddDays(-7).AddHours(14).AddMinutes(30),
                    Motivo = "Control general y limpieza dental"
                },
                new()
                {
                    IdMascota = mascotasIniciales[0].IdMascota,
                    FechaHora = baseHoy.AddDays(1).AddHours(10),
                    Motivo = "Revisión de seguimiento post-vacuna"
                },
                new()
                {
                    IdMascota = mascotasIniciales[1].IdMascota,
                    FechaHora = baseHoy.AddDays(2).AddHours(11).AddMinutes(30),
                    Motivo = "Control de peso y chequeo preventivo"
                },
                new()
                {
                    IdMascota = mascotasIniciales[3].IdMascota,
                    FechaHora = baseHoy.AddDays(3).AddHours(15),
                    Motivo = "Revisión de plumaje y suplementación"
                },
                new()
                {
                    IdMascota = mascotasIniciales[4].IdMascota,
                    FechaHora = baseHoy.AddDays(5).AddHours(9).AddMinutes(30),
                    Motivo = "Refuerzo vacuna triple felina"
                }
            };

            await context.CitasMedicas.AddRangeAsync(citasIniciales);
            await context.SaveChangesAsync();
        }
    }
}
