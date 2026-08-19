using CancionesWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace CancionesWeb.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        
    }
    
    public DbSet<Cancion> Canciones { get; set; }
}