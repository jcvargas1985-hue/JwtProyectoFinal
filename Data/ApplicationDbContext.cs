using JwtProyectoFinal.Models;
using Microsoft.EntityFrameworkCore;

namespace JwtProyectoFinal.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // Aquí defines qué entidades se convertirán en tablas
    public DbSet<Proyecto> Proyectos { get; set; }
    public DbSet<User> Usuarios { get; set; }
}