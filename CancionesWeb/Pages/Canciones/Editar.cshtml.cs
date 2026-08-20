using CancionesWeb.DTOs;
using CancionesWeb.Models;
using CancionesWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CancionesWeb.Pages.Canciones;

public class EditarModel : PageModel
{
    private readonly CancionService _service;

    [BindProperty]
    public Cancion Cancion { get; set; } = new();

    public EditarModel(CancionService service)
    {
        _service = service;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var cancion = await _service.ObtenerPorId(id);

        if (cancion == null)
        {
            return NotFound();
        }
        
        Cancion = cancion;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var dto = new CancionUpdateDto
        {
            Titulo = Cancion.Titulo,
            Artista = Cancion.Artista,
            Genero = Cancion.Genero,
            Calificacion = Cancion.Calificacion
        };

        var resultado = await _service.Actualizar(
            id,
            new Cancion
            {
                Titulo = dto.Titulo,
                Artista = dto.Artista,
                Genero = dto.Genero,
                Calificacion = dto.Calificacion
            }
        );

        if (resultado == null)
        {
            return NotFound();
        }

        return RedirectToPage("/Index");
    }
}