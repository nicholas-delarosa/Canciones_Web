using System.ComponentModel.DataAnnotations;

namespace CancionesWeb.DTOs;

public class CancionUpdateDto
{
    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(100, ErrorMessage = "El titulo no puede superar los 100 caracteres.")]
    public string Titulo { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "El artista es obligatorio")]
    [StringLength(100, ErrorMessage = "El artista no puede superar los 100 caracteres.")]
    public string Artista { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "El genero es obligatorio")]
    [StringLength(100, ErrorMessage = "El genero no puede superar los 50 caracteres.")]
    public string Genero { get; set; } = string.Empty;
    
    [Range(0, 10, ErrorMessage = "La calificación debe estar entre 0 y 10.")]
    public double Calificacion { get; set; }
}