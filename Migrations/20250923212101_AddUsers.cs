// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.Migrations.AddUsers
// Assembly: QRCerts.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 727CB6D4-E29D-47B1-9E4A-93BB4836AB5B
// Assembly location: C:\Users\allco\Downloads\QRCerts_full\src\QRCerts.Api\bin\Release\net8.0\publish\QRCerts.Api.dll

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using QRCerts.Api.Data;
using System;

#nullable enable
namespace QRCerts.Api.Migrations
{
  [DbContext(typeof (AppDbContext))]
  [Migration("20250923212101_AddUsers")]
  public class AddUsers : Migration
  {
    protected override void Up(
    #nullable disable
    MigrationBuilder migrationBuilder)
    {
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
      modelBuilder.HasAnnotation("ProductVersion", (object) "9.0.9").HasAnnotation("Relational:MaxIdentifierLength", (object) 128);
      modelBuilder.UseIdentityColumns();
      modelBuilder.Entity("QRCerts.Api.Models.Alumno", (Action<EntityTypeBuilder>) (b =>
      {
        b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType<Guid>("uniqueidentifier");
        b.Property<DateTime>("CreatedAt").HasColumnType<DateTime>("datetime2");
        b.Property<string>("NombreApellido").IsRequired(true).HasColumnType<string>("nvarchar(max)");
        b.Property<Guid>("OtecId").HasColumnType<Guid>("uniqueidentifier");
        b.Property<string>("RUT").IsRequired(true).HasColumnType<string>("nvarchar(450)");
        b.HasKey("Id");
        b.HasIndex("OtecId", "RUT");
        b.ToTable("Alumnos");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.Certificado", (Action<EntityTypeBuilder>) (b =>
      {
        b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType<Guid>("uniqueidentifier");
        b.Property<Guid>("AlumnoId").HasColumnType<Guid>("uniqueidentifier");
        b.Property<Guid?>("AlumnoId1").HasColumnType<Guid?>("uniqueidentifier");
        b.Property<string>("Code").IsRequired(true).HasColumnType<string>("nvarchar(450)");
        b.Property<Guid>("CursoId").HasColumnType<Guid>("uniqueidentifier");
        b.Property<Guid?>("CursoId1").HasColumnType<Guid?>("uniqueidentifier");
        b.Property<byte>("Estado").HasColumnType<byte>("tinyint");
        b.Property<Guid>("InscripcionId").HasColumnType<Guid>("uniqueidentifier");
        b.Property<Guid?>("InscripcionId1").HasColumnType<Guid?>("uniqueidentifier");
        b.Property<DateTime>("IssuedAt").HasColumnType<DateTime>("datetime2");
        b.Property<string>("PdfFilename").IsRequired(true).HasColumnType<string>("nvarchar(450)");
        b.HasKey("Id");
        b.HasIndex("AlumnoId");
        b.HasIndex("AlumnoId1");
        b.HasIndex("Code").IsUnique();
        b.HasIndex("CursoId");
        b.HasIndex("CursoId1");
        b.HasIndex("InscripcionId");
        b.HasIndex("InscripcionId1");
        b.HasIndex("PdfFilename").IsUnique();
        b.ToTable("Certificados");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.Curso", (Action<EntityTypeBuilder>) (b =>
      {
        b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType<Guid>("uniqueidentifier");
        b.Property<string>("BaseUrlPublica").IsRequired(true).HasColumnType<string>("nvarchar(max)");
        b.Property<DateTime>("CreatedAt").HasColumnType<DateTime>("datetime2");
        b.Property<byte>("Estado").HasColumnType<byte>("tinyint");
        b.Property<string>("FondoPath").IsRequired(true).HasColumnType<string>("nvarchar(max)");
        b.Property<bool>("IsBaseUrlBloqueada").HasColumnType<bool>("bit");
        b.Property<bool>("IsFondoBloqueado").HasColumnType<bool>("bit");
        b.Property<bool>("IsLayoutBloqueado").HasColumnType<bool>("bit");
        b.Property<string>("LayoutJson").HasColumnType<string>("nvarchar(max)");
        b.Property<string>("NombreReferencia").IsRequired(true).HasColumnType<string>("nvarchar(max)");
        b.Property<Guid>("OtecId").HasColumnType<Guid>("uniqueidentifier");
        b.Property<byte>("QrDestino").HasColumnType<byte>("tinyint");
        b.Property<DateTime>("UpdatedAt").HasColumnType<DateTime>("datetime2");
        b.HasKey("Id");
        b.HasIndex("OtecId");
        b.ToTable("Cursos");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.EmisionLote", (Action<EntityTypeBuilder>) (b =>
      {
        b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType<Guid>("uniqueidentifier");
        b.Property<Guid>("CursoId").HasColumnType<Guid>("uniqueidentifier");
        b.Property<byte>("Estado").HasColumnType<byte>("tinyint");
        b.Property<DateTime?>("FinishedAt").HasColumnType<DateTime?>("datetime2");
        b.Property<int>("Generados").HasColumnType<int>("int");
        b.Property<string>("Log").HasColumnType<string>("nvarchar(max)");
        b.Property<DateTime>("StartedAt").HasColumnType<DateTime>("datetime2");
        b.Property<int>("Total").HasColumnType<int>("int");
        b.HasKey("Id");
        b.HasIndex("CursoId");
        b.ToTable("Emisiones");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.Inscripcion", (Action<EntityTypeBuilder>) (b =>
      {
        b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType<Guid>("uniqueidentifier");
        b.Property<Guid>("AlumnoId").HasColumnType<Guid>("uniqueidentifier");
        b.Property<DateTime>("CreatedAt").HasColumnType<DateTime>("datetime2");
        b.Property<Guid>("CursoId").HasColumnType<Guid>("uniqueidentifier");
        b.Property<Guid?>("CursoId1").HasColumnType<Guid?>("uniqueidentifier");
        b.Property<string>("CursoTexto").IsRequired(true).HasColumnType<string>("nvarchar(max)");
        b.Property<string>("Texto1").IsRequired(true).HasColumnType<string>("nvarchar(max)");
        b.Property<string>("Texto2").IsRequired(true).HasColumnType<string>("nvarchar(max)");
        b.HasKey("Id");
        b.HasIndex("AlumnoId");
        b.HasIndex("CursoId1");
        b.HasIndex("CursoId", "AlumnoId").IsUnique();
        b.ToTable("Inscripciones");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.Otec", (Action<EntityTypeBuilder>) (b =>
      {
        b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType<Guid>("uniqueidentifier");
        b.Property<DateTime>("CreatedAt").HasColumnType<DateTime>("datetime2");
        b.Property<byte>("Estado").HasColumnType<byte>("tinyint");
        b.Property<string>("Nombre").IsRequired(true).HasColumnType<string>("nvarchar(max)");
        b.Property<string>("Slug").IsRequired(true).HasColumnType<string>("nvarchar(450)");
        b.HasKey("Id");
        b.HasIndex("Slug").IsUnique();
        b.ToTable("Otecs");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.OtecUser", (Action<EntityTypeBuilder>) (b =>
      {
        b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType<Guid>("uniqueidentifier");
        b.Property<DateTime>("CreatedAt").HasColumnType<DateTime>("datetime2");
        b.Property<string>("Email").IsRequired(true).HasColumnType<string>("nvarchar(max)");
        b.Property<byte>("Estado").HasColumnType<byte>("tinyint");
        b.Property<string>("NombreApellido").IsRequired(true).HasColumnType<string>("nvarchar(max)");
        b.Property<Guid>("OtecId").HasColumnType<Guid>("uniqueidentifier");
        b.Property<byte[]>("PasswordHash").IsRequired(true).HasColumnType<byte[]>("varbinary(max)");
        b.Property<string>("RUT").IsRequired(true).HasColumnType<string>("nvarchar(max)");
        b.Property<string>("Username").IsRequired(true).HasColumnType<string>("nvarchar(450)");
        b.HasKey("Id");
        b.HasIndex("OtecId");
        b.HasIndex("Username").IsUnique();
        b.ToTable("OtecUsers");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.Alumno", (Action<EntityTypeBuilder>) (b =>
      {
        b.HasOne("QRCerts.Api.Models.Otec", "Otec").WithMany().HasForeignKey("OtecId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        b.Navigation("Otec");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.Certificado", (Action<EntityTypeBuilder>) (b =>
      {
        b.HasOne("QRCerts.Api.Models.Alumno", (string) null).WithMany().HasForeignKey("AlumnoId").OnDelete(DeleteBehavior.NoAction).IsRequired();
        b.HasOne("QRCerts.Api.Models.Alumno", "Alumno").WithMany().HasForeignKey("AlumnoId1");
        b.HasOne("QRCerts.Api.Models.Curso", (string) null).WithMany().HasForeignKey("CursoId").OnDelete(DeleteBehavior.NoAction).IsRequired();
        b.HasOne("QRCerts.Api.Models.Curso", "Curso").WithMany().HasForeignKey("CursoId1");
        b.HasOne("QRCerts.Api.Models.Inscripcion", (string) null).WithMany().HasForeignKey("InscripcionId").OnDelete(DeleteBehavior.NoAction).IsRequired();
        b.HasOne("QRCerts.Api.Models.Inscripcion", "Inscripcion").WithMany().HasForeignKey("InscripcionId1");
        b.Navigation("Alumno");
        b.Navigation("Curso");
        b.Navigation("Inscripcion");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.Curso", (Action<EntityTypeBuilder>) (b =>
      {
        b.HasOne("QRCerts.Api.Models.Otec", "Otec").WithMany().HasForeignKey("OtecId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        b.Navigation("Otec");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.EmisionLote", (Action<EntityTypeBuilder>) (b =>
      {
        b.HasOne("QRCerts.Api.Models.Curso", "Curso").WithMany().HasForeignKey("CursoId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        b.Navigation("Curso");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.Inscripcion", (Action<EntityTypeBuilder>) (b =>
      {
        b.HasOne("QRCerts.Api.Models.Alumno", "Alumno").WithMany().HasForeignKey("AlumnoId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        b.HasOne("QRCerts.Api.Models.Curso", (string) null).WithMany().HasForeignKey("CursoId").OnDelete(DeleteBehavior.NoAction).IsRequired();
        b.HasOne("QRCerts.Api.Models.Curso", "Curso").WithMany().HasForeignKey("CursoId1");
        b.Navigation("Alumno");
        b.Navigation("Curso");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.OtecUser", (Action<EntityTypeBuilder>) (b =>
      {
        b.HasOne("QRCerts.Api.Models.Otec", "Otec").WithMany("Users").HasForeignKey("OtecId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        b.Navigation("Otec");
      }));
      modelBuilder.Entity("QRCerts.Api.Models.Otec", (Action<EntityTypeBuilder>) (b => b.Navigation("Users")));
    }
  }
}
