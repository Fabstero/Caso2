using Caso2.Application.Dtos;
using Caso2.Application.Mapping;
using Caso2.Application.Services;
using Caso2.Infrastructure.Data;
using Caso2.Infrastructure.Repositories;
using Caso2.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var primerError = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m))
                ?? "Revise los datos enviados en la solicitud.";

            return new BadRequestObjectResult(new Respuesta<object>
            {
                EsCorrecto = false,
                Codigo = 400,
                Mensaje = primerError
            });
        };
    });

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Clínica Veterinaria Mascotas Costa Rica - API REST",
        Version = "v1",
        Description = "API REST para la gestión de dueños, mascotas y citas médicas con Entity Framework Core y SQL Server."
    });
});

var conexion = builder.Configuration
    .GetConnectionString("ConexionSQLServer")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'ConexionSQLServer'.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(conexion));

builder.Services.AddScoped(typeof(IRepositorioGenerico<>), typeof(RepositorioGenerico<>));
builder.Services.AddScoped<IDuenoRepository, DuenoRepository>();
builder.Services.AddScoped<IMascotaRepository, MascotaRepository>();
builder.Services.AddScoped<ICitaMedicaRepository, CitaMedicaRepository>();

builder.Services.AddScoped<IDuenoServicio, DuenoServicio>();
builder.Services.AddScoped<IMascotaServicio, MascotaServicio>();
builder.Services.AddScoped<ICitaMedicaServicio, CitaMedicaServicio>();

builder.Services.AddAutoMapper(cfg => { }, typeof(MapeoClases));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await DbInitializer.InicializarAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Mascotas Costa Rica API v1");
        options.RoutePrefix = "swagger";
    });
}
else
{
    app.UseExceptionHandler();
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
