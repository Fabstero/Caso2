using Caso2.Domain.Entidades;
using Caso2.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Caso2.Infrastructure.Repositories;

public class CitaMedicaRepository : ICitaMedicaRepository
{
    private readonly ApplicationDbContext _context;

    public CitaMedicaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CitaMedica>> ObtenerTodosAsync()
    {
        return await _context.CitasMedicas
            .AsNoTracking()
            .Include(c => c.Mascota)
                .ThenInclude(m => m!.Dueno)
            .OrderByDescending(c => c.FechaHora)
            .ToListAsync();
    }

    public async Task<List<CitaMedica>> ObtenerFuturasAsync(DateTime fechaReferencia)
    {
        return await _context.CitasMedicas
            .AsNoTracking()
            .Include(c => c.Mascota)
                .ThenInclude(m => m!.Dueno)
            .Where(c => c.FechaHora >= fechaReferencia && c.Estado == "Scheduled")
            .OrderBy(c => c.FechaHora)
            .ToListAsync();
    }

    public async Task<List<CitaMedica>> ObtenerHistorialPorMascotaAsync(int idMascota)
    {
        return await _context.CitasMedicas
            .AsNoTracking()
            .Include(c => c.Mascota)
                .ThenInclude(m => m!.Dueno)
            .Where(c => c.IdMascota == idMascota)
            .OrderByDescending(c => c.FechaHora)
            .ToListAsync();
    }

    public async Task<CitaMedica?> ObtenerPorIdAsync(int idCita)
    {
        return await _context.CitasMedicas
            .AsNoTracking()
            .Include(c => c.Mascota)
                .ThenInclude(m => m!.Dueno)
            .FirstOrDefaultAsync(c => c.IdCita == idCita);
    }

    public async Task<bool> ExisteCitaEnMismaFechaHoraAsync(int idMascota, DateTime fechaHora, int? idCitaExcluir = null)
    {
        var citasMascota = await _context.CitasMedicas
            .AsNoTracking()
            .Where(c => c.IdMascota == idMascota)
            .Select(c => new { c.IdCita, c.FechaHora })
            .ToListAsync();

        return citasMascota.Any(c =>
            (!idCitaExcluir.HasValue || c.IdCita != idCitaExcluir.Value) &&
            c.FechaHora.Year == fechaHora.Year &&
            c.FechaHora.Month == fechaHora.Month &&
            c.FechaHora.Day == fechaHora.Day &&
            c.FechaHora.Hour == fechaHora.Hour &&
            c.FechaHora.Minute == fechaHora.Minute);
    }

    public async Task<CitaMedica> CrearAsync(CitaMedica cita)
    {
        await _context.CitasMedicas.AddAsync(cita);
        await _context.SaveChangesAsync();

        return await ObtenerPorIdAsync(cita.IdCita) ?? cita;
    }

    public async Task<bool> ActualizarAsync(CitaMedica cita)
    {
        var existente = await _context.CitasMedicas.FindAsync(cita.IdCita);
        if (existente == null)
        {
            return false;
        }

        existente.IdMascota = cita.IdMascota;
        existente.FechaHora = cita.FechaHora;
        existente.Motivo = cita.Motivo;
        existente.Notas = cita.Notas;
        existente.Estado = cita.Estado;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int idCita)
    {
        var existente = await _context.CitasMedicas.FindAsync(idCita);
        if (existente == null)
        {
            return false;
        }

        _context.CitasMedicas.Remove(existente);
        return await _context.SaveChangesAsync() > 0;
    }
}
