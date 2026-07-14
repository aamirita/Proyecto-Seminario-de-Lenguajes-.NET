using Microsoft.EntityFrameworkCore;
using SGE.Dominio.Expedientes;
using SGE.Dominio.Tramites;
using SGE.Dominio.Usuarios;

namespace SGE.Infraestructura;

public class SgeContext : DbContext
{
    public SgeContext(DbContextOptions<SgeContext> options) : base(options)
    {
    }

    public DbSet<Expediente> Expedientes { get; set; } = null!;
    public DbSet<Tramite> Tramites { get; set; } = null!;
    public DbSet<Usuario> Usuarios { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Expediente>().ComplexProperty(c => c.Caratula);
        modelBuilder.Entity<Tramite>().ComplexProperty(c => c.Contenido);
        modelBuilder.Entity<Usuario>().ComplexProperty(u => u.CorreoElectronico);
        modelBuilder.Entity<Usuario>().Property(p => p.Permisos).HasField("permisos");
    }
}