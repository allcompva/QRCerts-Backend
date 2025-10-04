// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.Services.CertificadosService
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
  public class CertificadosService : ICertificadosService
  {
    public Certificado getByPk(int Id)
    {
      try
      {
        return CertificadoDAL.getByPk(Id);
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public Certificado getByGuid(Guid AlumnoId, Guid CursoId)
    {
      try
      {
        return CertificadoDAL.getByGuid(AlumnoId, CursoId);
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public List<Certificado> read()
    {
      try
      {
        return CertificadoDAL.read();
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public int insert(Certificado obj)
    {
      try
      {
        return CertificadoDAL.insert(obj);
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public void update(Certificado obj)
    {
      try
      {
        CertificadoDAL.update(obj);
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public void delete(Guid idAlumno, Guid idCurso)
    {
      try
      {
        CertificadoDAL.delete(idAlumno, idCurso);
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public async Task<Certificado> CreateAsync(
      CreateCertificadoRequest request,
      CancellationToken cancellationToken = default (CancellationToken))
    {
      return await Task.Run<Certificado>((Func<Certificado>) (() =>
      {
        Guid guid = Guid.NewGuid();
        Guid id1 = string.IsNullOrEmpty(request.AlumnoId) ? Guid.Empty : Guid.Parse(request.AlumnoId);
        Guid id2 = string.IsNullOrEmpty(request.CursoId) ? Guid.Empty : Guid.Parse(request.CursoId);
        string rut = AlumnosDAL.GetById(id1).RUT;
        string nombreReferencia = CursosDAL.GetById(id2).NombreReferencia;
        Certificado async = new Certificado()
        {
          Id = guid,
          CursoId = id2,
          AlumnoId = id1,
          Code = request.Code,
          PdfFilename = this.generateSlug(nombreReferencia, rut),
          IssuedAt = DateTime.Now,
          url_landing = request.url_landing
        };
        CertificadoDAL.insert(async);
        return async;
      }));
    }

    private string generateSlug(string nombreCurso, string RUT)
    {
      try
      {
        return nombreCurso.ToLower().Replace(" ", "-").Replace(".", "").Replace(",", "").Replace(";", "").Replace(":", "").Replace("ñ", "n") + "_" + RUT.Replace(".", "").Replace("-", "");
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public async Task<bool> DeleteAsync(
      Guid idAlumno,
      Guid idCurso,
      CancellationToken cancellationToken = default (CancellationToken))
    {
      return await Task.Run<bool>((Func<bool>) (() =>
      {
        CertificadoDAL.delete(idAlumno, idCurso);
        return true;
      }));
    }
  }
}
