// Decompiled with JetBrains decompiler
// Type: QRCerts.Api.DAL.REGISTRO_ALUMNOS
// Assembly: QRCerts.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 727CB6D4-E29D-47B1-9E4A-93BB4836AB5B
// Assembly location: C:\Users\allco\Downloads\QRCerts_full\src\QRCerts.Api\bin\Release\net8.0\publish\QRCerts.Api.dll

using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

#nullable enable
namespace QRCerts.Api.DAL
{
    public class REGISTRO_ALUMNOS : DALBase
    {
        public Guid id_alumno { get; set; }

        public Guid id_curso { get; set; }
        public string observaciones { get; set; }


        public REGISTRO_ALUMNOS()
        {
            id_alumno = Guid.NewGuid();
            id_curso = Guid.NewGuid();
            observaciones = string.Empty;
        }

        private static List<REGISTRO_ALUMNOS> mapeo(SqlDataReader dr)
        {
            List<REGISTRO_ALUMNOS> registroAlumnosList = new List<REGISTRO_ALUMNOS>();
            if (dr.HasRows)
            {
                int ordinal1 = dr.GetOrdinal("id_alumno");
                int ordinal2 = dr.GetOrdinal("id_curso");
                while (dr.Read())
                {
                    REGISTRO_ALUMNOS registroAlumnos = new REGISTRO_ALUMNOS();
                    if (!dr.IsDBNull(ordinal1))
                        registroAlumnos.id_alumno = dr.GetGuid(ordinal1);
                    if (!dr.IsDBNull(ordinal2))
                        registroAlumnos.id_curso = dr.GetGuid(ordinal2);
                    registroAlumnosList.Add(registroAlumnos);
                }
            }
            return registroAlumnosList;
        }

        public static void Insert(REGISTRO_ALUMNOS obj)
        {
            try
            {
                string str =
                            @"INSERT INTO REGISTRO_ALUMNOS
                    (id_alumno,id_curso, observaciones)
                    VALUES
                    (@id_alumno,@id_curso, @observaciones)";
                using (SqlConnection connection = DALBase.GetConnection())
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.Text;
                    command.CommandText = str.ToString();
                    command.Parameters.AddWithValue("@id_alumno", (object)obj.id_alumno);
                    command.Parameters.AddWithValue("@id_curso", (object)obj.id_curso);
                    command.Parameters.AddWithValue("@observaciones", (object)obj.observaciones);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void delete(Guid id_alumno, Guid id_curso)
        {
            try
            {
                string str = @"DELETE REGISTRO_ALUMNOS 
                       WHERE id_alumno=@id_alumno AND id_curso=@id_curso";
                using (SqlConnection connection = DALBase.GetConnection())
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.Text;
                    command.CommandText = str.ToString();
                    command.Parameters.AddWithValue("@id_alumno", (object)id_alumno);
                    command.Parameters.AddWithValue("@id_curso", (object)id_curso);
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
