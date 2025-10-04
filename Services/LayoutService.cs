// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.Services.LayoutService
// Assembly: QRCerts.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 727CB6D4-E29D-47B1-9E4A-93BB4836AB5B
// Assembly location: C:\Users\allco\Downloads\QRCerts_full\src\QRCerts.Api\bin\Release\net8.0\publish\QRCerts.Api.dll

using QRCerts.Api.DAL;
using QRCerts.Api.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

#nullable enable
namespace QRCerts.Api.Services
{
  public class LayoutService : ILayoutService
  {
    public async Task<LayoutResponse> GetLayoutAsync(
      Guid cursoId,
      CancellationToken cancellationToken = default (CancellationToken))
    {
      return await Task.Run<LayoutResponse>((Func<LayoutResponse>) (() =>
      {
        Curso byId = CursosDAL.GetById(cursoId);
        if (byId == null)
          return new LayoutResponse()
          {
            LayoutJson = (string) null,
            IsLocked = false
          };
        return new LayoutResponse()
        {
          LayoutJson = byId.LayoutJson,
          IsLocked = byId.IsLayoutBloqueado
        };
      }));
    }

    public async Task<bool> UpdateLayoutAsync(
      Guid cursoId,
      UpdateLayoutRequest request,
      CancellationToken cancellationToken = default (CancellationToken))
    {
      return await Task.Run<bool>((Func<bool>) (() =>
      {
        Curso byId = CursosDAL.GetById(cursoId);
        if (byId == null || byId.IsLayoutBloqueado)
          return false;
        byId.LayoutJson = request.LayoutJson;
        byId.UpdatedAt = DateTime.UtcNow;
        CursosDAL.Update(byId);
        return true;
      }));
    }
  }
}
