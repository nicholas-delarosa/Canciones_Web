using CancionesWeb.DTOs;
using CancionesWeb.Models;
using CancionesWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace CancionesWeb.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CancionesController : ControllerBase
{
    private readonly CancionService _service;

    public CancionesController(CancionService service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<ActionResult<List<Cancion>>> GetCanciones()
    {
        var canciones = await _service.ObtenerTodas();
        
        return Ok(canciones);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<List<Cancion>>> GetCancion(int id)
    {
        var cancion = await _service.ObtenerPorId(id);

        if (cancion == null)
        {
            return NotFound();
        }

        return Ok(cancion);
    }

    [HttpPost]
    public async Task<ActionResult<Cancion>> CrearCancion(CancionCreateDto dto)
    {
        var cancion = new Cancion
        {
            Titulo = dto.Titulo,
            Artista = dto.Artista,
            Genero = dto.Genero,
            Calificacion = dto.Calificacion
        };

        var nuevaCancion = await _service.Crear(cancion);

        return CreatedAtAction(
            nameof(GetCancion),
            new { id = nuevaCancion.Id },
            nuevaCancion
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Cancion>> ActualizarCancion(int id, CancionUpdateDto dto)
    {
        var cancionActualizada = new Cancion
        {
            Titulo = dto.Titulo,
            Artista = dto.Artista,
            Genero = dto.Genero,
            Calificacion = dto.Calificacion
        };
        
        
        var cancion = await _service.Actualizar(id, cancionActualizada);

        if (cancion == null)
        {
            return NotFound();
        }
        
        return Ok(cancion);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<List<Cancion>>> EliminarCancion(int id)
    {
        var eliminado = await _service.Eliminar(id);

        if (!eliminado)
        {
            return NotFound();
        }
        return NoContent();
    }
}