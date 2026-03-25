using JwtProyectoFinal.Components;
using JwtProyectoFinal.Data;
using JwtProyectoFinal.Services;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar servicios de Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 2. Configurar MudBlazor
// Busca donde registraste MudBlazor y añade esto si no está:
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = false;
    config.SnackbarConfiguration.ShowCloseIcon = true;
    config.SnackbarConfiguration.VisibleStateDuration = 3000; // Dura 3 segundos
});

// 3. Configurar la Base de Datos SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=BaseDeDatosNueva.db"));

builder.Services.AddScoped<JwtProyectoFinal.Services.AuthService>();
builder.Services.AddScoped<ProyectoService>();
var app = builder.Build();
// 4. Configurar el pipeline de la aplicación
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

// Importante para los archivos de MudBlazor (CSS/JS)
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// --- ESTO FUERZA LA CREACIÓN DE LA TABLA AL ARRANCAR ---
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    // Esto borra cualquier duda y crea el archivo con sus tablas SI O SI
    context.Database.EnsureCreated();
}
// -------------------------------------------------------

app.Run();