using CancionesWeb.Data;
using CancionesWeb.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registrar Controllers
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddOpenApi();

// Base de datos
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
        )
    );

// Registrar Service
builder.Services.AddScoped<CancionService>();

var app = builder.Build();

// OpenAPI solo durante desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Lo dejamos desactivado temporalmente porque Rider
// está ejecutando nuestra aplicación únicamente por HTTP.
// app.UseHttpsRedirection();

// Conectar los Controllers con sus rutas
app.MapControllers();

app.Run();