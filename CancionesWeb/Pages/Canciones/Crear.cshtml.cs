using CancionesWeb.DTOs;
using CancionesWeb.Models;
using CancionesWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CancionesWeb.Pages.Canciones;

public class CrearModel : PageModel
{
    private readonly CancionService _service;
    
    [BindProperty]
    public CancionCreateDto Cancion { get; set; } = new();

    public CrearModel(CancionService service)
    {
        _service = service;
    }

    public void OnGet()
    {
        
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var cancion = new Cancion
        {
            Titulo = Cancion.Titulo,
            Artista = Cancion.Artista,
            Genero = Cancion.Genero,
            Calificacion = Cancion.Calificacion
        };

        await _service.Crear(cancion);

        return RedirectToPage("/Index");
    }
}