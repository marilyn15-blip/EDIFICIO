using Microsoft.EntityFrameworkCore;
using ASP.Docentes.Models;

namespace ASP.Docentes.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Docente> Docentes { get; set; }
        public DbSet<Aula> Aulas { get; set; }
    }
}
