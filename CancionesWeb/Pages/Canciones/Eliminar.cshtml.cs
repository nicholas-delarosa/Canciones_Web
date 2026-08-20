using CancionesWeb.Models;
using CancionesWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CancionesWeb.Pages.Canciones;

public class EliminarModel : PageModel
{
    private readonly CancionService _service;
    
    public Cancion Cancion { get; set; } = new();

    public EliminarModel(CancionService service)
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
        var eliminado = await _service.Eliminar(id);

        if (!eliminado)
        {
            return NotFound();
        }

        return RedirectToPage("/Index");
    }
}