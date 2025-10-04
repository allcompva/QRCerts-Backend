// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.DAL.AlumnosDAL
// Assembly: QRCerts.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 727CB6D4-E29D-47B1-9E4A-93BB4836AB5B
// Assembly location: C:\Users\allco\Downloads\QRCerts_full\src\QRCerts.Api\bin\Release\net8.0\publish\QRCerts.Api.dll

using Microsoft.Data.SqlClient;
using QRCerts.Api.Models;
using System;
using System.Collections.Generic;
using System.Data;

#nullable enable
namespace QRCerts.Api.DAL
{
  public class AlumnosDAL : DALBase
  {
    public Guid Id { get; set; }

    public Guid OtecId { get; set; }

    public string NombreApellido { get; set; } = string.Empty;

    public string RUT { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string certificado_otorgado { get; set; }

    public string motivo_entrega { get; set; }

    public bool certificado { get; set; }

    public AlumnosDAL()
    {
      this.NombreApellido = string.Empty;
      this.RUT = string.Empty;
      this.certificado_otorgado = string.Empty;
      this.motivo_entrega = string.Empty;
      this.certificado = false;
    }

    private static List<Alumno> mapeo(SqlDataReader dr)
    {
      List<Alumno> alumnoList = new List<Alumno>();
      if (dr.HasRows)
      {
        while (dr.Read())
        {
          Alumno alumno = new Alumno();
          if (!dr.IsDBNull(0))
            alumno.Id = dr.GetGuid(0);
          if (!dr.IsDBNull(1))
            alumno.OtecId = dr.GetGuid(1);
          if (!dr.IsDBNull(2))
            alumno.NombreApellido = dr.GetString(2);
          if (!dr.IsDBNull(3))
            alumno.RUT = dr.GetString(3);
          if (!dr.IsDBNull(4))
            alumno.CreatedAt = dr.GetDateTime(4);
          alumnoList.Add(alumno);
        }
      }
      return alumnoList;
    }

    private static List<Alumno> mapeoWithOtec(SqlDataReader dr)
    {
      List<Alumno> alumnoList = new List<Alumno>();
      if (dr.HasRows)
      {
        int ordinal1 = dr.GetOrdinal("Id");
        int ordinal2 = dr.GetOrdinal("OtecId");
        int ordinal3 = dr.GetOrdinal("NombreApellido");
        int ordinal4 = dr.GetOrdinal("RUT");
        int ordinal5 = dr.GetOrdinal("CreatedAt");
        int ordinal6 = dr.GetOrdinal("certificado_otorgado");
        int ordinal7 = dr.GetOrdinal("motivo_entrega");
        int ordinal8 = dr.GetOrdinal("certificado");
        while (dr.Read())
        {
          Alumno alumno = new Alumno();
          if (!dr.IsDBNull(ordinal1))
            alumno.Id = dr.GetGuid(ordinal1);
          if (!dr.IsDBNull(ordinal2))
            alumno.OtecId = dr.GetGuid(ordinal2);
          if (!dr.IsDBNull(ordinal3))
            alumno.NombreApellido = dr.GetString(ordinal3);
          if (!dr.IsDBNull(ordinal4))
            alumno.RUT = dr.GetString(ordinal4);
          if (!dr.IsDBNull(ordinal5))
            alumno.CreatedAt = dr.GetDateTime(ordinal5);
          if (!dr.IsDBNull(ordinal6))
            alumno.certificado_otorgado = dr.GetString(ordinal6);
          if (!dr.IsDBNull(ordinal7))
            alumno.motivo_entrega = dr.GetString(ordinal7);
          if (!dr.IsDBNull(ordinal8))
            alumno.certificado = dr.GetBoolean(ordinal8);
          alumnoList.Add(alumno);
        }
      }
      return alumnoList;
    }

    private static List<Alumno> mapeoWithRegistro(SqlDataReader dr)
    {
      List<Alumno> alumnoList = new List<Alumno>();
      if (dr.HasRows)
      {
        int ordinal1 = dr.GetOrdinal("Id");
        int ordinal2 = dr.GetOrdinal("OtecId");
        int ordinal3 = dr.GetOrdinal("NombreApellido");
        int ordinal4 = dr.GetOrdinal("RUT");
        int ordinal5 = dr.GetOrdinal("CreatedAt");
        int ordinal6 = dr.GetOrdinal("certificado_otorgado");
        int ordinal7 = dr.GetOrdinal("motivo_entrega");
        int ordinal8 = dr.GetOrdinal("certificado");
        while (dr.Read())
        {
          Alumno alumno = new Alumno();
          if (!dr.IsDBNull(ordinal1))
            alumno.Id = dr.GetGuid(ordinal1);
          if (!dr.IsDBNull(ordinal2))
            alumno.OtecId = dr.GetGuid(ordinal2);
          if (!dr.IsDBNull(ordinal3))
            alumno.NombreApellido = dr.GetString(ordinal3);
          if (!dr.IsDBNull(ordinal4))
            alumno.RUT = dr.GetString(ordinal4);
          if (!dr.IsDBNull(ordinal5))
            alumno.CreatedAt = dr.GetDateTime(ordinal5);
          if (!dr.IsDBNull(ordinal6))
            alumno.certificado_otorgado = dr.GetString(ordinal6);
          if (!dr.IsDBNull(ordinal7))
            alumno.motivo_entrega = dr.GetString(ordinal7);
          if (!dr.IsDBNull(ordinal8))
            alumno.certificado = dr.GetInt32(ordinal8) == 1;
          alumnoList.Add(alumno);
        }
      }
      return alumnoList;
    }

    public static List<Alumno> GetByOtecId(Guid otecId)
    {
      try
      {
        List<Alumno> alumnoList = new List<Alumno>();
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = "SELECT a.Id, a.OtecId, a.NombreApellido, a.RUT, a.CreatedAt,\r\n                                              o.Id, o.Nombre, o.Slug, o.Estado, o.CreatedAt\r\n                                       FROM Alumnos a\r\n                                       LEFT JOIN Otecs o ON a.OtecId = o.Id\r\n                                       WHERE a.OtecId = @OtecId\r\n                                       ORDER BY a.NombreApellido";
          command.Parameters.AddWithValue("@OtecId", (object) otecId);
          command.Connection.Open();
          return AlumnosDAL.mapeoWithOtec(command.ExecuteReader());
        }
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static Alumno GetById(Guid id)
    {
      try
      {
        string str = "SELECT *\r\n                              FROM Alumnos a\r\n                              WHERE a.Id = @Id";
        Alumno byId = (Alumno) null;
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = str.ToString();
          command.Parameters.AddWithValue("@Id", (object) id);
          command.Connection.Open();
          List<Alumno> alumnoList = AlumnosDAL.mapeo(command.ExecuteReader());
          if (alumnoList.Count != 0)
            byId = alumnoList[0];
        }
        return byId;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static Alumno GetByIdCert(Guid idAlumno, Guid idCurso)
    {
      try
      {
        string str = "SELECT\r\n\t                        a.Id,\r\n\t                        a.OtecId,\r\n\t                        a.NombreApellido,\r\n\t                        a.RUT,\r\n\t                        a.CreatedAt,\r\n\t                        r.calificacion,\r\n\t                        r.observaciones,\r\n\t                        r.certificado_otorgado,\r\n\t                        r.motivo_entrega,\r\n\t                        ISNULL((SELECT 1 FROM Certificados B \r\n\t                        WHERE A.Id=B.AlumnoId AND B.CursoId=@id_curso), '') \r\n\t                        AS certificado\r\n                        FROM Alumnos a\r\n\t                        INNER JOIN REGISTRO_ALUMNOS r ON a.Id = r.id_alumno\r\n                        WHERE a.Id = @Id";
        Alumno byIdCert = (Alumno) null;
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = str.ToString();
          command.Parameters.AddWithValue("@Id", (object) idAlumno);
          command.Parameters.AddWithValue("@id_curso", (object) idCurso);
          command.Connection.Open();
          List<Alumno> alumnoList = AlumnosDAL.mapeoWithRegistro(command.ExecuteReader());
          if (alumnoList.Count != 0)
            byIdCert = alumnoList[0];
        }
        return byIdCert;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static Alumno GetByOtecAndRut(Guid otecId, string rut)
    {
      try
      {
        string str = "SELECT a.Id, a.OtecId, a.NombreApellido, a.RUT, a.CreatedAt,\r\n                                     o.Id, o.Nombre, o.Slug, o.Estado, o.CreatedAt\r\n                              FROM Alumnos a\r\n                              LEFT JOIN Otecs o ON a.OtecId = o.Id\r\n                              WHERE a.OtecId = @OtecId AND a.RUT = @RUT";
        Alumno byOtecAndRut = (Alumno) null;
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = str.ToString();
          command.Parameters.AddWithValue("@OtecId", (object) otecId);
          command.Parameters.AddWithValue("@RUT", (object) rut);
          command.Connection.Open();
          List<Alumno> alumnoList = AlumnosDAL.mapeoWithOtec(command.ExecuteReader());
          if (alumnoList.Count != 0)
            byOtecAndRut = alumnoList[0];
        }
        return byOtecAndRut;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static Guid Insert(Alumno obj)
    {
      try
      {
        obj.Id = Guid.NewGuid();
        obj.CreatedAt = DateTime.UtcNow;
        string str = "INSERT INTO Alumnos(\r\n                    Id, OtecId, NombreApellido, RUT, CreatedAt\r\n                )\r\n                VALUES\r\n                (\r\n                    @Id, @OtecId, @NombreApellido, @RUT, @CreatedAt\r\n                )";
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = str.ToString();
          command.Parameters.AddWithValue("@Id", (object) obj.Id);
          command.Parameters.AddWithValue("@OtecId", (object) obj.OtecId);
          command.Parameters.AddWithValue("@NombreApellido", (object) obj.NombreApellido);
          command.Parameters.AddWithValue("@RUT", (object) obj.RUT);
          command.Parameters.AddWithValue("@CreatedAt", (object) obj.CreatedAt);
          command.Connection.Open();
          command.ExecuteNonQuery();
          return obj.Id;
        }
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static void Update(Alumno obj)
    {
      try
      {
        string str = "UPDATE Alumnos SET\r\n                    OtecId=@OtecId,\r\n                    NombreApellido=@NombreApellido,\r\n                    RUT=@RUT\r\n                WHERE\r\n                    Id=@Id";
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = str.ToString();
          command.Parameters.AddWithValue("@Id", (object) obj.Id);
          command.Parameters.AddWithValue("@OtecId", (object) obj.OtecId);
          command.Parameters.AddWithValue("@NombreApellido", (object) obj.NombreApellido);
          command.Parameters.AddWithValue("@RUT", (object) obj.RUT);
          command.Connection.Open();
          command.ExecuteNonQuery();
        }
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static List<Alumno> GetByCursoId(Guid cursoId)
    {
      try
      {
        List<Alumno> alumnoList = new List<Alumno>();
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = "SELECT DISTINCT\r\n\t                        a.Id,\r\n\t                        a.OtecId,\r\n\t                        a.NombreApellido,\r\n\t                        a.RUT,\r\n\t                        a.CreatedAt,\r\n\t                        r.calificacion,\r\n\t                        r.observaciones,\r\n\t                        r.certificado_otorgado,\r\n\t                        r.motivo_entrega,\r\n\t                        ISNULL((SELECT 1 FROM Certificados B \r\n\t                        WHERE A.Id=B.AlumnoId AND B.CursoId=@id_curso), '') \r\n\t                        AS certificado\r\n                        FROM Alumnos a\r\n\t                        INNER JOIN REGISTRO_ALUMNOS r ON a.Id = r.id_alumno\r\n                        WHERE r.id_curso = @id_curso\r\n                        ORDER BY a.NombreApellido";
          command.Parameters.AddWithValue("@id_curso", (object) cursoId);
          command.Connection.Open();
          return AlumnosDAL.mapeoWithRegistro(command.ExecuteReader());
        }
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static void Delete(Alumno obj)
    {
      try
      {
        string str = "DELETE FROM Alumnos WHERE Id=@Id";
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = str.ToString();
          command.Parameters.AddWithValue("@Id", (object) obj.Id);
          command.Connection.Open();
          command.ExecuteNonQuery();
        }
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
  }
}
