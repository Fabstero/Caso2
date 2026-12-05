using Caso2.Domain.Entidades;
using Caso2.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Caso2.Infrastructure.Repositories;

public class DuenoRepository : IDuenoRepository
{
    private readonly ApplicationDbContext _context;

    public DuenoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Dueno>> ObtenerTodosAsync()
    {
        return await _context.Duenos
            .AsNoTracking()
            .OrderBy(d => d.Nombre)
            .ToListAsync();
    }

    public async Task<Dueno?> ObtenerPorIdAsync(int idDueno)
    {
        return await _context.Duenos
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.IdDueno == idDueno);
    }

    public async Task<bool> TieneMascotasAsync(int idDueno)
    {
        return await _context.Mascotas
            .AsNoTracking()
            .AnyAsync(m => m.IdDueno == idDueno);
    }

    public async Task<Dictionary<int, int>> ObtenerConteoMascotasPorDuenoAsync()
    {
        return await _context.Mascotas
            .AsNoTracking()
            .GroupBy(m => m.IdDueno)
            .Select(g => new { IdDueno = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.IdDueno, x => x.Total);
    }

    public async Task<Dueno> CrearAsync(Dueno dueno)
    {
        await _context.Duenos.AddAsync(dueno);
        await _context.SaveChangesAsync();
        return dueno;
    }

    public async Task<bool> ActualizarAsync(Dueno dueno)
    {
        var existente = await _context.Duenos.FindAsync(dueno.IdDueno);
        if (existente == null)
        {
            return false;
        }

        existente.Nombre = dueno.Nombre;
        existente.Telefono = dueno.Telefono;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int idDueno)
    {
        var existente = await _context.Duenos.FindAsync(idDueno);
        if (existente == null)
        {
            return false;
        }

        _context.Duenos.Remove(existente);
        return await _context.SaveChangesAsync() > 0;
    }
}
