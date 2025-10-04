// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.Models.Curso
// Assembly: QRCerts.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 727CB6D4-E29D-47B1-9E4A-93BB4836AB5B
// Assembly location: C:\Users\allco\Downloads\QRCerts_full\src\QRCerts.Api\bin\Release\net8.0\publish\QRCerts.Api.dll

using System;

#nullable enable
namespace QRCerts.Api.Models
{
  public class Curso
  {
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OtecId { get; set; }

    public Otec? Otec { get; set; }

    public string NombreReferencia { get; set; } = string.Empty;

    public string BaseUrlPublica { get; set; } = string.Empty;

    public byte QrDestino { get; set; } = 1;

    public string FondoPath { get; set; } = string.Empty;

    public string? LayoutJson { get; set; }

    public byte Estado { get; set; } = 1;

    public bool IsFondoBloqueado { get; set; } = true;

    public bool IsBaseUrlBloqueada { get; set; } = true;

    public bool IsLayoutBloqueado { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
  }
}
