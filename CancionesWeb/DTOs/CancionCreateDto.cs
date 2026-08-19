namespace CancionesWeb.DTOs;

public class CancionCreateDto
{
    public string Titulo { get; set; } = string.Empty;
    
    public string Artista { get; set; } = string.Empty;
    
    public string Genero { get; set; } = string.Empty;
    
    public double Calificacion { get; set; }
}