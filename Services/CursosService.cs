// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.Services.CursosService
// Assembly: QRCerts.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 727CB6D4-E29D-47B1-9E4A-93BB4836AB5B
// Assembly location: C:\Users\allco\Downloads\QRCerts_full\src\QRCerts.Api\bin\Release\net8.0\publish\QRCerts.Api.dll

using QRCerts.Api.DAL;
using QRCerts.Api.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

#nullable enable
namespace QRCerts.Api.Services
{
  public class CursosService : ICursosService
  {
    public async Task<List<Curso>> GetAllAsync(CancellationToken cancellationToken = default (CancellationToken))
    {
      return await Task.Run<List<Curso>>((Func<List<Curso>>) (() => CursosDAL.GetAll()));
    }

    public async Task<Curso?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default (CancellationToken))
    {
      return await Task.Run<Curso>((Func<Curso>) (() => CursosDAL.GetById(id)));
    }

    public async Task<Curso> CreateAsync(
      CreateCursoRequest request,
      CancellationToken cancellationToken = default (CancellationToken))
    {
      return await Task.Run<Curso>((Func<Curso>) (() =>
      {
        Guid guid = string.IsNullOrEmpty(request.OtecId) ? Guid.Empty : Guid.Parse(request.OtecId);
        Curso async = new Curso()
        {
          OtecId = guid,
          NombreReferencia = request.NombreReferencia,
          BaseUrlPublica = request.BaseUrlPublica.TrimEnd('/'),
          QrDestino = (byte) request.QrDestino,
          FondoPath = request.FondoPath,
          Estado = (byte) request.Estado,
          IsFondoBloqueado = true,
          IsBaseUrlBloqueada = true,
          IsLayoutBloqueado = false
        };
        CursosDAL.Insert(async);
        return async;
      }));
    }

    public async Task<Curso> UpdateAsync(
      Guid id,
      UpdateCursoRequest request,
      CancellationToken cancellationToken = default (CancellationToken))
    {
      return await Task.Run<Curso>((Func<Curso>) (() =>
      {
        Curso byId = CursosDAL.GetById(id);
        if (byId == null)
          throw new ArgumentException("Curso no encontrado", nameof (id));
        if (request.NombreReferencia != null)
          byId.NombreReferencia = request.NombreReferencia;
        if (request.BaseUrlPublica != null)
          byId.BaseUrlPublica = request.BaseUrlPublica.TrimEnd('/');
        int? nullable;
        if (request.QrDestino.HasValue)
        {
          Curso curso = byId;
          nullable = request.QrDestino;
          int num = (int) (byte) nullable.Value;
          curso.QrDestino = (byte) num;
        }
        if (request.FondoPath != null)
          byId.FondoPath = request.FondoPath;
        nullable = request.Estado;
        if (nullable.HasValue)
        {
          Curso curso = byId;
          nullable = request.Estado;
          int num = (int) (byte) nullable.Value;
          curso.Estado = (byte) num;
        }
        CursosDAL.Update(byId);
        return byId;
      }));
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default (CancellationToken))
    {
      return await Task.Run<bool>((Func<bool>) (() =>
      {
        Curso byId = CursosDAL.GetById(id);
        if (byId == null)
          return false;
        CursosDAL.Delete(byId);
        return true;
      }));
    }
  }
}
