using Caso2.Domain.Entidades;
using Caso2.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Caso2.Infrastructure.Repositories;

public class MascotaRepository : IMascotaRepository
{
    private readonly ApplicationDbContext _context;

    public MascotaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Mascota>> ObtenerTodosAsync()
    {
        return await _context.Mascotas
            .AsNoTracking()
            .Include(m => m.Dueno)
            .OrderBy(m => m.Nombre)
            .ToListAsync();
    }

    public async Task<List<Mascota>> ObtenerPorDuenoAsync(int idDueno)
    {
        return await _context.Mascotas
            .AsNoTracking()
            .Include(m => m.Dueno)
            .Where(m => m.IdDueno == idDueno)
            .OrderBy(m => m.Nombre)
            .ToListAsync();
    }

    public async Task<Mascota?> ObtenerPorIdAsync(int idMascota)
    {
        return await _context.Mascotas
            .AsNoTracking()
            .Include(m => m.Dueno)
            .FirstOrDefaultAsync(m => m.IdMascota == idMascota);
    }

    public async Task<Dictionary<int, int>> ObtenerConteoCitasPorMascotaAsync()
    {
        return await _context.CitasMedicas
            .AsNoTracking()
            .GroupBy(c => c.IdMascota)
            .Select(g => new { IdMascota = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.IdMascota, x => x.Total);
    }

    public async Task<Mascota> CrearAsync(Mascota mascota)
    {
        await _context.Mascotas.AddAsync(mascota);
        await _context.SaveChangesAsync();

        return await ObtenerPorIdAsync(mascota.IdMascota) ?? mascota;
    }

    public async Task<bool> ActualizarAsync(Mascota mascota)
    {
        var existente = await _context.Mascotas.FindAsync(mascota.IdMascota);
        if (existente == null)
        {
            return false;
        }

        existente.Nombre = mascota.Nombre;
        existente.Especie = mascota.Especie;
        existente.Edad = mascota.Edad;
        existente.IdDueno = mascota.IdDueno;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int idMascota)
    {
        var existente = await _context.Mascotas.FindAsync(idMascota);
        if (existente == null)
        {
            return false;
        }

        _context.Mascotas.Remove(existente);
        return await _context.SaveChangesAsync() > 0;
    }
}
