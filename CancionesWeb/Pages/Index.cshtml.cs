using CancionesWeb.Models;
using CancionesWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CancionesWeb.Pages;

public class IndexModel : PageModel
{
    private readonly CancionService _service;

    public List<Cancion> Canciones { get; set; } = [];

    public IndexModel(CancionService service)
    {
        _service = service;
    }

    public async Task OnGetAsync()
    {
        Canciones = await _service.ObtenerTodas();
    }
}