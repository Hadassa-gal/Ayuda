using Ayuda.src.modules.Equipo.domain.entities;
using Ayuda.src.modules.torneos.entities;
using Ayuda.src.modules.Persona.domain.entities;
using Microsoft.EntityFrameworkCore;
namespace Ayuda.src.Shared.Helpers
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
        public DbSet<Torneo> Torneo { get; set; }
        public DbSet<Equipo> Equipo { get; set; }
        public DbSet<Persona> Persona { get; set; }
    }
}