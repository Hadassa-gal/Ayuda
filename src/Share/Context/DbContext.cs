using Ayuda.src.modules.Equipo.domain.entities;
using Ayuda.src.modules.torneos.entities;
using Ayuda.src.modules.Persona.domain.entities;
using Microsoft.EntityFrameworkCore;
using Ayuda.src.modules.Jugador.domain.entities;
using Ayuda.src.modules.TorneoEquipo.entities;
using Ayuda.src.modules.JugadorEquipo.entities;
using Ayuda.src.modules.Transferencia.entities;
namespace Ayuda.src.Shared.Helpers
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<TorneoEquipo>().HasKey(te => new { te.TorneoId, te.EquipoId });
            modelBuilder.Entity<Torneo>().HasKey(t => new { t.Id });
            modelBuilder.Entity<JugadorEquipo>().HasKey(je => new { je.JugadorId, je.EquipoId });
            modelBuilder.Entity<Transferencia>().HasKey(t => new { t.Id });
        }
        public DbSet<Torneo> Torneo { get; set; }
        public DbSet<Equipo> Equipo { get; set; }
        public DbSet<Persona> Persona { get; set; }
        public DbSet<Jugador> Jugador { get; set; }
        public DbSet<TorneoEquipo> TorneoEquipo { get; set; }
        public DbSet<JugadorEquipo> JugadorEquipo { get; set; }
        public DbSet<Transferencia> Transferencia { get; set; }
    }
}