using Microsoft.EntityFrameworkCore;
using GestionEstudiantes.Models;

namespace GestionEstudiantes.Data
{
    public class UniversidadContext : DbContext
    {
        public UniversidadContext(DbContextOptions<UniversidadContext> options)
            : base(options)
        {
        }

        public DbSet<Estudiante> Estudiantes { get; set; }
    }
}

