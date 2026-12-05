# Clínica Veterinaria Mascotas Costa Rica — Caso Práctico #2

Sistema web administrativo desarrollado en **.NET 10** con arquitectura por capas (**Domain**, **Infrastructure**, **Application**, **API REST** y **Web MVC**), **Entity Framework Core** sobre **SQL Server**, patrón **Repository** e inyección de dependencias nativa.

## Estructura de la Solución (`Caso2.slnx`)

- **`Caso2.Domain`**: Entidades de dominio (`Dueno`, `Mascota`, `CitaMedica`).
- **`Caso2.Infrastructure`**: `ApplicationDbContext` (SQL Server), migraciones de EF Core, script SQL de referencia (`Data/schema.sql`), `DbInitializer` con datos iniciales, `IRepositorioGenerico<T>` / `RepositorioGenerico<T>` y repositorios específicos (`DuenoRepository`, `MascotaRepository`, `CitaMedicaRepository`).
- **`Caso2.Application`**: DTOs (`DuenoDto`, `MascotaDto`, `CitaMedicaDto`, `ResumenClinicaDto`, `Respuesta<T>`), perfil de `AutoMapper` (`MapeoClases`) y servicios de negocio con validaciones (`DuenoServicio`, `MascotaServicio`, `CitaMedicaServicio`).
- **`Caso2.API`**: API REST en ASP.NET Core con Swagger (`/swagger`) para dueños (`/api/duenos`), mascotas (`/api/mascotas`) y citas médicas (`/api/citas`).
- **`Caso2`**: Aplicación Web MVC con Bootstrap 5, DataTables y SweetAlert2 que consume `Caso2.API` mediante `HttpClient` inyectado en el contenedor de dependencias.

## Funcionalidades y Validaciones

- **Dueños de Mascotas**: Registro, listado, edición y eliminación bloqueada (`409 Conflict`) si el dueño aún tiene mascotas registradas. Validación de teléfono de 8 dígitos (`88881234` o `8888-1234`).
- **Mascotas**: Registro asociado a dueño, consulta general y filtrada por dueño, edición, eliminación y acceso al historial médico. Validación de edad `>= 0`.
- **Citas Médicas**: Programación indicando mascota, fecha/hora y motivo, vista de citas futuras ordenadas cronológicamente, historial completo por mascota y bloqueo de citas duplicadas para la misma mascota en la misma fecha y hora (validado en servicio y con índice `UNIQUE` en SQL Server).

## Configuración y Ejecución

### 1. Base de datos SQL Server

La cadena de conexión por defecto en `Caso2.API/appsettings.json` utiliza LocalDB:

```json
"ConnectionStrings": {
  "ConexionSQLServer": "Server=(localdb)\\mssqllocaldb;Database=MascotasCostaRicaDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Si utilizas `.\SQLEXPRESS` u otra instancia de SQL Server, ajusta `ConexionSQLServer` en `Caso2.API/appsettings.json`.

Al iniciar `Caso2.API`, `DbInitializer` aplica automáticamente las migraciones de Entity Framework Core y carga datos de ejemplo si la base de datos está vacía. También puedes ejecutar manualmente:

```bash
dotnet ef database update --project Caso2.Infrastructure --startup-project Caso2.API
```

O crear las tablas manualmente en SQL Server Management Studio usando `Caso2.Infrastructure/Data/schema.sql`.

### 2. Ejecutar API REST y Aplicación MVC

En Visual Studio, configura **Múltiples proyectos de inicio** (`Caso2.API` y `Caso2`), o ejecútalos en dos terminales:

```bash
# Terminal 1 - API REST (Swagger en https://localhost:7267/swagger)
dotnet run --project Caso2.API/Caso2.API.csproj --launch-profile https

# Terminal 2 - Aplicación MVC (https://localhost:7169)
dotnet run --project Caso2/Caso2.csproj --launch-profile https
```

*(Si ejecutas ambos con el perfil `http`, recuerda ajustar `Api:BaseUrl` en `Caso2/appsettings.json` a `http://localhost:5267`.)*
