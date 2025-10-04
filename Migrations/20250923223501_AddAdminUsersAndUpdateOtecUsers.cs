// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.Migrations.AddAdminUsersAndUpdateOtecUsers
// Assembly: QRCerts.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 727CB6D4-E29D-47B1-9E4A-93BB4836AB5B
// Assembly location: C:\Users\allco\Downloads\QRCerts_full\src\QRCerts.Api\bin\Release\net8.0\publish\QRCerts.Api.dll

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using QRCerts.Api.Data;
using System;

#nullable enable
namespace QRCerts.Api.Migrations
{
  [DbContext(typeof (AppDbContext))]
  [Migration("20250923223501_AddAdminUsersAndUpdateOtecUsers")]
  public class AddAdminUsersAndUpdateOtecUsers : Migration
  {
    protected override void Up(
    #nullable disable
    MigrationBuilder migrationBuilder)
    {
      migrationBuilder.CreateTable("AdminUsers", table =>
      {
        ColumnsBuilder columnsBuilder1 = table;
        bool? unicode1 = new bool?();
        int? maxLength1 = new int?();
        bool? fixedLength1 = new bool?();
        int? precision1 = new int?();
        int? nullable = new int?();
        int? scale1 = nullable;
        bool? stored1 = new bool?();
        OperationBuilder<AddColumnOperation> operationBuilder1 = columnsBuilder1.Column<string>("nvarchar(450)", unicode1, maxLength1, fixedLength: fixedLength1, precision: precision1, scale: scale1, stored: stored1);
        ColumnsBuilder columnsBuilder2 = table;
        nullable = new int?(100);
        bool? unicode2 = new bool?();
        int? maxLength2 = nullable;
        bool? fixedLength2 = new bool?();
        int? precision2 = new int?();
        int? scale2 = new int?();
        bool? stored2 = new bool?();
        OperationBuilder<AddColumnOperation> operationBuilder2 = columnsBuilder2.Column<string>("nvarchar(100)", unicode2, maxLength2, fixedLength: fixedLength2, precision: precision2, scale: scale2, stored: stored2);
        ColumnsBuilder columnsBuilder3 = table;
        nullable = new int?((int) byte.MaxValue);
        bool? unicode3 = new bool?();
        int? maxLength3 = nullable;
        bool? fixedLength3 = new bool?();
        int? precision3 = new int?();
        int? scale3 = new int?();
        bool? stored3 = new bool?();
        OperationBuilder<AddColumnOperation> operationBuilder3 = columnsBuilder3.Column<string>("nvarchar(255)", unicode3, maxLength3, fixedLength: fixedLength3, precision: precision3, scale: scale3, stored: stored3);
        ColumnsBuilder columnsBuilder4 = table;
        nullable = new int?(200);
        bool? unicode4 = new bool?();
        int? maxLength4 = nullable;
        bool? fixedLength4 = new bool?();
        int? precision4 = new int?();
        int? scale4 = new int?();
        bool? stored4 = new bool?();
        OperationBuilder<AddColumnOperation> operationBuilder4 = columnsBuilder4.Column<string>("nvarchar(200)", unicode4, maxLength4, nullable: true, fixedLength: fixedLength4, precision: precision4, scale: scale4, stored: stored4);
        ColumnsBuilder columnsBuilder5 = table;
        nullable = new int?(100);
        bool? unicode5 = new bool?();
        int? maxLength5 = nullable;
        bool? fixedLength5 = new bool?();
        int? precision5 = new int?();
        int? scale5 = new int?();
        bool? stored5 = new bool?();
        OperationBuilder<AddColumnOperation> operationBuilder5 = columnsBuilder5.Column<string>("nvarchar(100)", unicode5, maxLength5, nullable: true, fixedLength: fixedLength5, precision: precision5, scale: scale5, stored: stored5);
        OperationBuilder<AddColumnOperation> operationBuilder6 = table.Column<bool>("bit");
        OperationBuilder<AddColumnOperation> operationBuilder7 = table.Column<DateTime>("datetime2");
        OperationBuilder<AddColumnOperation> operationBuilder8 = table.Column<DateTime>("datetime2", nullable: true);
        return new
        {
          Id = operationBuilder1,
          Username = operationBuilder2,
          PasswordHash = operationBuilder3,
          Email = operationBuilder4,
          FullName = operationBuilder5,
          IsActive = operationBuilder6,
          CreatedAt = operationBuilder7,
          LastLoginAt = operationBuilder8
        };
      }, constraints: table => table.PrimaryKey("PK_AdminUsers", x => x.Id));
      migrationBuilder.CreateIndex("IX_AdminUsers_Username", "AdminUsers", "Username", unique: true);
      migrationBuilder.DropColumn("PasswordHash", "OtecUsers");
      MigrationBuilder migrationBuilder1 = migrationBuilder;
      int? nullable1 = new int?((int) byte.MaxValue);
      bool? unicode6 = new bool?();
      int? maxLength6 = nullable1;
      bool? fixedLength6 = new bool?();
      int? precision6 = new int?();
      int? scale6 = new int?();
      bool? stored6 = new bool?();
      migrationBuilder1.AddColumn<string>("PasswordHash", "OtecUsers", "nvarchar(255)", unicode6, maxLength6, defaultValue: (object) "", fixedLength: fixedLength6, precision: precision6, scale: scale6, stored: stored6);
      MigrationBuilder migrationBuilder2 = migrationBuilder;
      bool? unicode7 = new bool?();
      nullable1 = new int?();
      int? maxLength7 = nullable1;
      bool? fixedLength7 = new bool?();
      nullable1 = new int?();
      int? precision7 = nullable1;
      nullable1 = new int?();
      int? scale7 = nullable1;
      bool? stored7 = new bool?();
      migrationBuilder2.AddColumn<DateTime>("LastLoginAt", "OtecUsers", "datetime2", unicode7, maxLength7, nullable: true, fixedLength: fixedLength7, precision: precision7, scale: scale7, stored: stored7);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable("AdminUsers");
      migrationBuilder.DropColumn("PasswordHash", "OtecUsers");
      migrationBuilder.DropColumn("LastLoginAt", "OtecUsers");
      MigrationBuilder migrationBuilder1 = migrationBuilder;
      object obj = (object) new byte[0];
      bool? unicode = new bool?();
      int? maxLength = new int?();
      object defaultValue = obj;
      bool? fixedLength = new bool?();
      int? precision = new int?();
      int? scale = new int?();
      bool? stored = new bool?();
      migrationBuilder1.AddColumn<byte[]>("PasswordHash", "OtecUsers", "varbinary(max)", unicode, maxLength, defaultValue: defaultValue, fixedLength: fixedLength, precision: precision, scale: scale, stored: stored);
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
      modelBuilder.HasAnnotation("ProductVersion", (object) "9.0.9").HasAnnotation("Relational:MaxIdentifierLength", (object) 128);
      modelBuilder.UseIdentityColumns();
      modelBuilder.Entity("QRCerts.Api.Models.AdminUser", (Action<EntityTypeBuilder>) (b =>
      {
        b.Property<string>("Id").HasColumnType<string>("nvarchar(450)");
        b.Property<DateTime>("CreatedAt").HasColumnType<DateTime>("datetime2");
        b.Property<string>("Email").HasMaxLength(200).HasColumnType<string>("nvarchar(200)");
        b.Property<string>("FullName").HasMaxLength(100).HasColumnType<string>("nvarchar(100)");
        b.Property<bool>("IsActive").HasColumnType<bool>("bit");
        b.Property<DateTime?>("LastLoginAt").HasColumnType<DateTime?>("datetime2");
        b.Property<string>("PasswordHash").IsRequired(true).HasMaxLength((int) byte.MaxValue).HasColumnType<string>("nvarchar(255)");
        b.Property<string>("Username").IsRequired(true).HasMaxLength(100).HasColumnType<string>("nvarchar(100)");
        b.HasKey("Id");
        b.HasIndex("Username").IsUnique();
        b.ToTable("AdminUsers");
      }));
    }
  }
}
