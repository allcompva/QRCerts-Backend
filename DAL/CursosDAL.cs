// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.DAL.CursosDAL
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
  public class CursosDAL : DALBase
  {
    private static List<Curso> mapeo(SqlDataReader dr)
    {
      List<Curso> cursoList = new List<Curso>();
      if (dr.HasRows)
      {
        while (dr.Read())
        {
          Curso curso = new Curso();
          if (!dr.IsDBNull(0))
            curso.Id = dr.GetGuid(0);
          if (!dr.IsDBNull(1))
            curso.OtecId = dr.GetGuid(1);
          if (!dr.IsDBNull(2))
            curso.NombreReferencia = dr.GetString(2);
          if (!dr.IsDBNull(3))
            curso.BaseUrlPublica = dr.GetString(3);
          if (!dr.IsDBNull(4))
            curso.QrDestino = dr.GetByte(4);
          if (!dr.IsDBNull(5))
            curso.FondoPath = dr.GetString(5);
          if (!dr.IsDBNull(6))
            curso.LayoutJson = dr.GetString(6);
          if (!dr.IsDBNull(7))
            curso.Estado = dr.GetByte(7);
          if (!dr.IsDBNull(8))
            curso.IsFondoBloqueado = dr.GetBoolean(8);
          if (!dr.IsDBNull(9))
            curso.IsBaseUrlBloqueada = dr.GetBoolean(9);
          if (!dr.IsDBNull(10))
            curso.IsLayoutBloqueado = dr.GetBoolean(10);
          if (!dr.IsDBNull(11))
            curso.CreatedAt = dr.GetDateTime(11);
          if (!dr.IsDBNull(12))
            curso.UpdatedAt = dr.GetDateTime(12);
          cursoList.Add(curso);
        }
      }
      return cursoList;
    }

    public static List<Curso> GetAll()
    {
      try
      {
        List<Curso> cursoList = new List<Curso>();
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = "SELECT Id, OtecId, NombreReferencia, BaseUrlPublica, QrDestino, FondoPath,\r\n                                       LayoutJson, Estado, IsFondoBloqueado, IsBaseUrlBloqueada, IsLayoutBloqueado,\r\n                                       CreatedAt, UpdatedAt FROM Cursos ORDER BY UpdatedAt DESC";
          command.Connection.Open();
          return CursosDAL.mapeo(command.ExecuteReader());
        }
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static Curso GetById(Guid id)
    {
      try
      {
        string str = "SELECT Id, OtecId, NombreReferencia, BaseUrlPublica, QrDestino, FondoPath,\r\n                              LayoutJson, Estado, IsFondoBloqueado, IsBaseUrlBloqueada, IsLayoutBloqueado,\r\n                              CreatedAt, UpdatedAt FROM Cursos WHERE Id = @Id";
        Curso byId = (Curso) null;
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = str.ToString();
          command.Parameters.AddWithValue("@Id", (object) id);
          command.Connection.Open();
          List<Curso> cursoList = CursosDAL.mapeo(command.ExecuteReader());
          if (cursoList.Count != 0)
            byId = cursoList[0];
        }
        return byId;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static Guid Insert(Curso obj)
    {
      try
      {
        obj.Id = Guid.NewGuid();
        obj.CreatedAt = DateTime.UtcNow;
        obj.UpdatedAt = DateTime.UtcNow;
        string str = "INSERT INTO Cursos(\r\n                    Id, OtecId, NombreReferencia, BaseUrlPublica, QrDestino, FondoPath,\r\n                    LayoutJson, Estado, IsFondoBloqueado, IsBaseUrlBloqueada, IsLayoutBloqueado,\r\n                    CreatedAt, UpdatedAt\r\n                )\r\n                VALUES\r\n                (\r\n                    @Id, @OtecId, @NombreReferencia, @BaseUrlPublica, @QrDestino, @FondoPath,\r\n                    @LayoutJson, @Estado, @IsFondoBloqueado, @IsBaseUrlBloqueada, @IsLayoutBloqueado,\r\n                    @CreatedAt, @UpdatedAt\r\n                )";
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = str.ToString();
          command.Parameters.AddWithValue("@Id", (object) obj.Id);
          command.Parameters.AddWithValue("@OtecId", (object) obj.OtecId);
          command.Parameters.AddWithValue("@NombreReferencia", (object) obj.NombreReferencia);
          command.Parameters.AddWithValue("@BaseUrlPublica", (object) obj.BaseUrlPublica);
          command.Parameters.AddWithValue("@QrDestino", (object) obj.QrDestino);
          command.Parameters.AddWithValue("@FondoPath", (object) obj.FondoPath);
          command.Parameters.AddWithValue("@LayoutJson", (object) obj.LayoutJson ?? (object) DBNull.Value);
          command.Parameters.AddWithValue("@Estado", (object) obj.Estado);
          command.Parameters.AddWithValue("@IsFondoBloqueado", (object) obj.IsFondoBloqueado);
          command.Parameters.AddWithValue("@IsBaseUrlBloqueada", (object) obj.IsBaseUrlBloqueada);
          command.Parameters.AddWithValue("@IsLayoutBloqueado", (object) obj.IsLayoutBloqueado);
          command.Parameters.AddWithValue("@CreatedAt", (object) obj.CreatedAt);
          command.Parameters.AddWithValue("@UpdatedAt", (object) obj.UpdatedAt);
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

    public static void Update(Curso obj)
    {
      try
      {
        obj.UpdatedAt = DateTime.UtcNow;
        string str = "UPDATE Cursos SET\r\n                    OtecId=@OtecId,\r\n                    NombreReferencia=@NombreReferencia,\r\n                    BaseUrlPublica=@BaseUrlPublica,\r\n                    QrDestino=@QrDestino,\r\n                    FondoPath=@FondoPath,\r\n                    LayoutJson=@LayoutJson,\r\n                    Estado=@Estado,\r\n                    IsFondoBloqueado=@IsFondoBloqueado,\r\n                    IsBaseUrlBloqueada=@IsBaseUrlBloqueada,\r\n                    IsLayoutBloqueado=@IsLayoutBloqueado,\r\n                    UpdatedAt=@UpdatedAt\r\n                WHERE\r\n                    Id=@Id";
        using (SqlConnection connection = DALBase.GetConnection())
        {
          SqlCommand command = connection.CreateCommand();
          command.CommandType = CommandType.Text;
          command.CommandText = str.ToString();
          command.Parameters.AddWithValue("@Id", (object) obj.Id);
          command.Parameters.AddWithValue("@OtecId", (object) obj.OtecId);
          command.Parameters.AddWithValue("@NombreReferencia", (object) obj.NombreReferencia);
          command.Parameters.AddWithValue("@BaseUrlPublica", (object) obj.BaseUrlPublica);
          command.Parameters.AddWithValue("@QrDestino", (object) obj.QrDestino);
          command.Parameters.AddWithValue("@FondoPath", (object) obj.FondoPath);
          command.Parameters.AddWithValue("@LayoutJson", (object) obj.LayoutJson ?? (object) DBNull.Value);
          command.Parameters.AddWithValue("@Estado", (object) obj.Estado);
          command.Parameters.AddWithValue("@IsFondoBloqueado", (object) obj.IsFondoBloqueado);
          command.Parameters.AddWithValue("@IsBaseUrlBloqueada", (object) obj.IsBaseUrlBloqueada);
          command.Parameters.AddWithValue("@IsLayoutBloqueado", (object) obj.IsLayoutBloqueado);
          command.Parameters.AddWithValue("@UpdatedAt", (object) obj.UpdatedAt);
          command.Connection.Open();
          command.ExecuteNonQuery();
        }
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static void Delete(Curso obj)
    {
      try
      {
        string str = "DELETE FROM Cursos WHERE Id=@Id";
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
