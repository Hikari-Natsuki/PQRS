using Microsoft.EntityFrameworkCore;
using PQRSUsuario.Developer.Model;

namespace PQRSUsuario.Developer.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<PQRS> PQRSdb => Set<PQRS>();
        public DbSet<TipoPQRS> TipoPQRSdb => Set<TipoPQRS>();
        public DbSet<Ciudad> CiudadUsDB => Set<Ciudad>();
        public DbSet<Usuario> FuncionarioResponsableDB => Set<Usuario>();
        public DbSet<Dependencia> DependenciaDB => Set<Dependencia>();
        public DbSet<Estado> EstadoDB => Set<Estado>();
        public DbSet<Calendario> CalendarioDB => Set<Calendario>();
    }
}
