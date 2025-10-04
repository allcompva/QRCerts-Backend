// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.Migrations.Init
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
  [Migration("20250923150708_Init")]
  public class Init : Migration
  {
    protected override void Up(
    #nullable disable
    MigrationBuilder migrationBuilder)
    {
      migrationBuilder.CreateTable("Otecs", table => new
      {
        Id = table.Column<Guid>("uniqueidentifier"),
        Nombre = table.Column<string>("nvarchar(max)"),
        Slug = table.Column<string>("nvarchar(450)"),
        Estado = table.Column<byte>("tinyint"),
        CreatedAt = table.Column<DateTime>("datetime2")
      }, constraints: table => table.PrimaryKey("PK_Otecs", x => x.Id));
      migrationBuilder.CreateTable("Alumnos", table => new
      {
        Id = table.Column<Guid>("uniqueidentifier"),
        OtecId = table.Column<Guid>("uniqueidentifier"),
        NombreApellido = table.Column<string>("nvarchar(max)"),
        RUT = table.Column<string>("nvarchar(450)"),
        CreatedAt = table.Column<DateTime>("datetime2")
      }, constraints: table =>
      {
        table.PrimaryKey("PK_Alumnos", x => x.Id);
        table.ForeignKey("FK_Alumnos_Otecs_OtecId", x => x.OtecId, "Otecs", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.Cascade);
      });
      migrationBuilder.CreateTable("Cursos", table => new
      {
        Id = table.Column<Guid>("uniqueidentifier"),
        OtecId = table.Column<Guid>("uniqueidentifier"),
        NombreReferencia = table.Column<string>("nvarchar(max)"),
        BaseUrlPublica = table.Column<string>("nvarchar(max)"),
        QrDestino = table.Column<byte>("tinyint"),
        FondoPath = table.Column<string>("nvarchar(max)"),
        LayoutJson = table.Column<string>("nvarchar(max)", nullable: true),
        Estado = table.Column<byte>("tinyint"),
        IsFondoBloqueado = table.Column<bool>("bit"),
        IsBaseUrlBloqueada = table.Column<bool>("bit"),
        IsLayoutBloqueado = table.Column<bool>("bit"),
        CreatedAt = table.Column<DateTime>("datetime2"),
        UpdatedAt = table.Column<DateTime>("datetime2")
      }, constraints: table =>
      {
        table.PrimaryKey("PK_Cursos", x => x.Id);
        table.ForeignKey("FK_Cursos_Otecs_OtecId", x => x.OtecId, "Otecs", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.Cascade);
      });
      migrationBuilder.CreateTable("OtecUsers", table => new
      {
        Id = table.Column<Guid>("uniqueidentifier"),
        OtecId = table.Column<Guid>("uniqueidentifier"),
        NombreApellido = table.Column<string>("nvarchar(max)"),
        RUT = table.Column<string>("nvarchar(max)"),
        Email = table.Column<string>("nvarchar(max)"),
        Username = table.Column<string>("nvarchar(450)"),
        PasswordHash = table.Column<byte[]>("varbinary(max)"),
        Estado = table.Column<byte>("tinyint"),
        CreatedAt = table.Column<DateTime>("datetime2")
      }, constraints: table =>
      {
        table.PrimaryKey("PK_OtecUsers", x => x.Id);
        table.ForeignKey("FK_OtecUsers_Otecs_OtecId", x => x.OtecId, "Otecs", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.Cascade);
      });
      migrationBuilder.CreateTable("Emisiones", table => new
      {
        Id = table.Column<Guid>("uniqueidentifier"),
        CursoId = table.Column<Guid>("uniqueidentifier"),
        Total = table.Column<int>("int"),
        Generados = table.Column<int>("int"),
        Estado = table.Column<byte>("tinyint"),
        StartedAt = table.Column<DateTime>("datetime2"),
        FinishedAt = table.Column<DateTime>("datetime2", nullable: true),
        Log = table.Column<string>("nvarchar(max)", nullable: true)
      }, constraints: table =>
      {
        table.PrimaryKey("PK_Emisiones", x => x.Id);
        table.ForeignKey("FK_Emisiones_Cursos_CursoId", x => x.CursoId, "Cursos", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.Cascade);
      });
      migrationBuilder.CreateTable("Inscripciones", table => new
      {
        Id = table.Column<Guid>("uniqueidentifier"),
        CursoId = table.Column<Guid>("uniqueidentifier"),
        CursoId1 = table.Column<Guid>("uniqueidentifier", nullable: true),
        AlumnoId = table.Column<Guid>("uniqueidentifier"),
        CursoTexto = table.Column<string>("nvarchar(max)"),
        Texto1 = table.Column<string>("nvarchar(max)"),
        Texto2 = table.Column<string>("nvarchar(max)"),
        CreatedAt = table.Column<DateTime>("datetime2")
      }, constraints: table =>
      {
        table.PrimaryKey("PK_Inscripciones", x => x.Id);
        table.ForeignKey("FK_Inscripciones_Alumnos_AlumnoId", x => x.AlumnoId, "Alumnos", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.Cascade);
        table.ForeignKey("FK_Inscripciones_Cursos_CursoId", x => x.CursoId, "Cursos", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.NoAction);
        table.ForeignKey("FK_Inscripciones_Cursos_CursoId1", x => x.CursoId1, "Cursos", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.NoAction);
      });
      migrationBuilder.CreateTable("Certificados", table => new
      {
        Id = table.Column<Guid>("uniqueidentifier"),
        CursoId = table.Column<Guid>("uniqueidentifier"),
        CursoId1 = table.Column<Guid>("uniqueidentifier", nullable: true),
        AlumnoId = table.Column<Guid>("uniqueidentifier"),
        AlumnoId1 = table.Column<Guid>("uniqueidentifier", nullable: true),
        InscripcionId = table.Column<Guid>("uniqueidentifier"),
        InscripcionId1 = table.Column<Guid>("uniqueidentifier", nullable: true),
        Code = table.Column<string>("nvarchar(450)"),
        PdfFilename = table.Column<string>("nvarchar(450)"),
        IssuedAt = table.Column<DateTime>("datetime2"),
        Estado = table.Column<byte>("tinyint")
      }, constraints: table =>
      {
        table.PrimaryKey("PK_Certificados", x => x.Id);
        table.ForeignKey("FK_Certificados_Alumnos_AlumnoId", x => x.AlumnoId, "Alumnos", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.NoAction);
        table.ForeignKey("FK_Certificados_Alumnos_AlumnoId1", x => x.AlumnoId1, "Alumnos", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.NoAction);
        table.ForeignKey("FK_Certificados_Cursos_CursoId", x => x.CursoId, "Cursos", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.NoAction);
        table.ForeignKey("FK_Certificados_Cursos_CursoId1", x => x.CursoId1, "Cursos", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.NoAction);
        table.ForeignKey("FK_Certificados_Inscripciones_InscripcionId", x => x.InscripcionId, "Inscripciones", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.NoAction);
        table.ForeignKey("FK_Certificados_Inscripciones_InscripcionId1", x => x.InscripcionId1, "Inscripciones", "Id", (string) null, ReferentialAction.NoAction, ReferentialAction.NoAction);
      });
      migrationBuilder.CreateIndex("IX_Alumnos_OtecId_RUT", "Alumnos", new string[2]
      {
        "OtecId",
        "RUT"
      });
      migrationBuilder.CreateIndex("IX_Certificados_AlumnoId", "Certificados", "AlumnoId");
      migrationBuilder.CreateIndex("IX_Certificados_AlumnoId1", "Certificados", "AlumnoId1");
      migrationBuilder.CreateIndex("IX_Certificados_Code", "Certificados", "Code", unique: true);
      migrationBuilder.CreateIndex("IX_Certificados_CursoId", "Certificados", "CursoId");
      migrationBuilder.CreateIndex("IX_Certificados_CursoId1", "Certificados", "CursoId1");
      migrationBuilder.CreateIndex("IX_Certificados_InscripcionId", "Certificados", "InscripcionId");
      migrationBuilder.CreateIndex("IX_Certificados_InscripcionId1", "Certificados", "InscripcionId1");
      migrationBuilder.CreateIndex("IX_Certificados_PdfFilename", "Certificados", "PdfFilename", unique: true);
      migrationBuilder.CreateIndex("IX_Cursos_OtecId", "Cursos", "OtecId");
      migrationBuilder.CreateIndex("IX_Emisiones_CursoId", "Emisiones", "CursoId");
      migrationBuilder.CreateIndex("IX_Inscripciones_AlumnoId", "Inscripciones", "AlumnoId");
      migrationBuilder.CreateIndex("IX_Inscripciones_CursoId_AlumnoId", "Inscripciones", new string[2]
      {
        "CursoId",
        "AlumnoId"
      }, unique: true);
      migrationBuilder.CreateIndex("IX_Inscripciones_CursoId1", "Inscripciones", "CursoId1");
      migrationBuilder.CreateIndex("IX_Otecs_Slug", "Otecs", "Slug", unique: true);
      migrationBuilder.CreateIndex("IX_OtecUsers_OtecId", "OtecUsers", "OtecId");
      migrationBuilder.CreateIndex("IX_OtecUsers_Username", "OtecUsers", "Username", unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable("Certificados");
      migrationBuilder.DropTable("Emisiones");
      migrationBuilder.DropTable("OtecUsers");
      migrationBuilder.DropTable("Inscripciones");
      migrationBuilder.DropTable("Alumnos");
      migrationBuilder.DropTable("Cursos");
      migrationBuilder.DropTable("Otecs");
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
