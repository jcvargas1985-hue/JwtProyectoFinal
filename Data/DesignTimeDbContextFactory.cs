using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using JwtProyectoFinal.Data;

namespace JwtProyectoFinal.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            // Aquí le damos la ruta a piñón fijo para que la migración no se pierda
            optionsBuilder.UseSqlite("Data Source=ProyectosSeguros.db");

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
