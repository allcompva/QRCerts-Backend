// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.Data.AppDbContext
// Assembly: QRCerts.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 727CB6D4-E29D-47B1-9E4A-93BB4836AB5B
// Assembly location: C:\Users\allco\Downloads\QRCerts_full\src\QRCerts.Api\bin\Release\net8.0\publish\QRCerts.Api.dll

using Microsoft.EntityFrameworkCore;
using QRCerts.Api.Models;
using System;
using System.Linq.Expressions;

#nullable enable
namespace QRCerts.Api.Data
{
  public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext((DbContextOptions) options)
  {
    public DbSet<AdminUser> AdminUsers => this.Set<AdminUser>();

    public DbSet<Otec> Otecs => this.Set<Otec>();

    public DbSet<OtecUser> OtecUsers => this.Set<OtecUser>();

    public DbSet<Curso> Cursos => this.Set<Curso>();

    public DbSet<Alumno> Alumnos => this.Set<Alumno>();

    public DbSet<Certificado> Certificados => this.Set<Certificado>();

    public DbSet<EmisionLote> Emisiones => this.Set<EmisionLote>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
      base.OnModelCreating(mb);
      mb.Entity<AdminUser>().HasIndex((Expression<Func<AdminUser, object>>) (x => x.Username)).IsUnique(true);
      mb.Entity<Otec>().HasIndex((Expression<Func<Otec, object>>) (x => x.Slug)).IsUnique(true);
      mb.Entity<OtecUser>().HasIndex((Expression<Func<OtecUser, object>>) (x => x.Username)).IsUnique(true);
      mb.Entity<Alumno>().HasIndex((Expression<Func<Alumno, object>>) (x => new
      {
        OtecId = x.OtecId,
        RUT = x.RUT
      }));
      mb.Entity<Certificado>().HasIndex((Expression<Func<Certificado, object>>) (x => x.Code)).IsUnique(true);
      mb.Entity<Certificado>().HasIndex((Expression<Func<Certificado, object>>) (x => x.PdfFilename)).IsUnique(true);
      mb.Entity<Certificado>().HasOne<Curso>().WithMany((string) null).HasForeignKey((Expression<Func<Certificado, object>>) (c => (object) c.CursoId)).OnDelete(DeleteBehavior.NoAction);
      mb.Entity<Certificado>().HasOne<Alumno>().WithMany((string) null).HasForeignKey((Expression<Func<Certificado, object>>) (c => (object) c.AlumnoId)).OnDelete(DeleteBehavior.NoAction);
    }
  }
}
