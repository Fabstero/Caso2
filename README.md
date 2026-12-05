# Clínica Veterinaria Mascotas Costa Rica — Caso Práctico #2

Sistema web administrativo desarrollado en **.NET 10** con arquitectura por capas (**Domain**, **Infrastructure**, **Application**, **API REST** y **Web MVC**), **Entity Framework Core** sobre **SQLite (`Caso2.Infrastructure/veterinaria.db`)**, patrón **Repository** e inyección de dependencias nativa.

## Estructura de la Solución (`Caso2.slnx`)

- **`Caso2.Domain`**: Entidades de dominio (`Dueno`, `Mascota`, `CitaMedica`).
- **`Caso2.Infrastructure`**: `ApplicationDbContext` mapeado al esquema de `veterinaria.db` (`Owners`, `Pets`, `Appointments`), `DbInitializer` con `PRAGMA foreign_keys = ON;`, script de referencia (`Data/schema.sql`), `IRepositorioGenerico<T>` / `RepositorioGenerico<T>` y repositorios específicos (`DuenoRepository`, `MascotaRepository`, `CitaMedicaRepository`).
- **`Caso2.Application`**: DTOs (`DuenoDto`, `MascotaDto`, `CitaMedicaDto`, `ResumenClinicaDto`, `Respuesta<T>`), perfil de `AutoMapper` (`MapeoClases`) y servicios de negocio con validaciones (`DuenoServicio`, `MascotaServicio`, `CitaMedicaServicio`).
- **`Caso2.API`**: API REST en ASP.NET Core con Swagger (`/swagger`) para dueños (`/api/duenos`), mascotas (`/api/mascotas`) y citas médicas (`/api/citas`).
- **`Caso2`**: Aplicación Web MVC con Bootstrap 5, DataTables y SweetAlert2 que consume `Caso2.API` mediante `HttpClient` inyectado en el contenedor de dependencias.

## Base de datos SQLite (`Caso2.Infrastructure/veterinaria.db`)

La conexión en `Caso2.API/appsettings.json` apunta directamente a `Caso2.Infrastructure/veterinaria.db`:

```json
"ConnectionStrings": {
  "ConexionSQLite": "Data Source=../Caso2.Infrastructure/veterinaria.db;Foreign Keys=True"
}
```

Tablas mapeadas:
- `Owners` (`Id`, `FullName`, `PhoneNumber`, `CreatedAt`)
- `Pets` (`Id`, `OwnerId`, `Name`, `Species`, `Age`) — `ON DELETE RESTRICT` hacia `Owners`
- `Appointments` (`Id`, `PetId`, `AppointmentDate`, `Reason`, `Notes`, `Status`) — `UNIQUE (PetId, AppointmentDate)` y `ON DELETE CASCADE` hacia `Pets`

## Cómo ejecutar

En Visual Studio, configura **Múltiples proyectos de inicio** (`Caso2.API` y `Caso2`), o ejecútalos en dos terminales:

```bash
# Terminal 1 - API REST (Swagger en https://localhost:7267/swagger)
dotnet run --project Caso2.API/Caso2.API.csproj --launch-profile https

# Terminal 2 - Aplicación MVC (https://localhost:7169)
dotnet run --project Caso2/Caso2.csproj --launch-profile https
```
