namespace CancionesWeb.Models;

public class Cancion
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Artista  { get; set; }
    public string Genero { get; set; }
    public double Calificacion  { get; set; }
}