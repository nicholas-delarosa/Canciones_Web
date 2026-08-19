using CancionesWeb.Data;
using CancionesWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace CancionesWeb.Services;

public class CancionService
{
    private readonly AppDbContext _context;

    public CancionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cancion>> ObtenerTodas()
    {
        return await _context.Canciones.ToListAsync();
    }

    public async Task<Cancion?> ObtenerPorId(int id)
    {
        return await _context.Canciones.FindAsync(id);
    }

    public async Task<Cancion> Crear(Cancion cancion)
    {
        _context.Canciones.Add(cancion);

        await _context.SaveChangesAsync();

        return cancion;
    }

    public async Task<Cancion?> Actualizar(int id, Cancion cancionActualizada)
    {
        var cancion = await _context.Canciones.FindAsync(id);

        if (cancion == null)
        {
            return null;
        }
        
        cancion.Titulo = cancionActualizada.Titulo;
        cancion.Artista = cancionActualizada.Artista;
        cancion.Genero = cancionActualizada.Genero;
        cancion.Calificacion = cancionActualizada.Calificacion;

        await _context.SaveChangesAsync();

        return cancion;
    }

    public async Task<bool> Eliminar(int id)
    {
        var cancion = await _context.Canciones.FindAsync(id);

        if (cancion == null)
        {
            return false;
        }

        _context.Canciones.Remove(cancion);

        await _context.SaveChangesAsync();

        return true;
    }
}