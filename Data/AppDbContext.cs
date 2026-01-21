using Microsoft.EntityFrameworkCore;
using QRCerts.Api.Models;
namespace QRCerts.Api.Data {
  /// <summary>DbContext principal con índices y unicidades según especificación.</summary>
  public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<Otec> Otecs => Set<Otec>();
    public DbSet<OtecUser> OtecUsers => Set<OtecUser>();
    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<Alumno> Alumnos => Set<Alumno>();
    public DbSet<Certificado> Certificados => Set<Certificado>();
    public DbSet<EmisionLote> Emisiones => Set<EmisionLote>();
    protected override void OnModelCreating(ModelBuilder mb){
      base.OnModelCreating(mb);
      mb.Entity<AdminUser>().HasIndex(x=>x.Username).IsUnique();
      mb.Entity<Otec>().HasIndex(x=>x.Slug).IsUnique();
      mb.Entity<OtecUser>().HasIndex(x=>x.Username).IsUnique();
      mb.Entity<Alumno>().HasIndex(x=> new { x.OtecId, x.RUT });
      mb.Entity<Certificado>().HasIndex(x=>x.Code).IsUnique();
      mb.Entity<Certificado>().HasIndex(x=>x.PdfFilename).IsUnique();

      mb.Entity<Certificado>()
        .HasOne<Curso>()
        .WithMany()
        .HasForeignKey(c => c.CursoId)
        .OnDelete(DeleteBehavior.NoAction);

      mb.Entity<Certificado>()
        .HasOne<Alumno>()
        .WithMany()
        .HasForeignKey(c => c.AlumnoId)
        .OnDelete(DeleteBehavior.NoAction);
    }
  }
}
