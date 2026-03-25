using JwtProyectoFinal.Data;
using JwtProyectoFinal.Entidades;
using JwtProyectoFinal.Models;
using Microsoft.EntityFrameworkCore;

namespace JwtProyectoFinal.Services
{
    public class ProyectoService
    {
        private readonly ApplicationDbContext _context;

        public ProyectoService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Obtener todos los proyectos
        public async Task<List<Proyecto>> GetProyectosAsync()
        {
            return await _context.Proyectos.ToListAsync();
        }

        // Guardar uno nuevo
        public async Task<bool> AddProyectoAsync(Proyecto proyecto)
        {
            _context.Proyectos.Add(proyecto);
            return await _context.SaveChangesAsync() > 0;
        }

        // Actualizar uno existente
        public async Task<bool> UpdateProyectoAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        // Eliminar
        public async Task<bool> DeleteProyectoAsync(Proyecto proyecto)
        {
            _context.Proyectos.Remove(proyecto);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}