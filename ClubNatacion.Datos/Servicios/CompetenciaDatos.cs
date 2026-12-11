using ClubNatacion.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Datos.Servicios
{
    public class CompetenciaDatos
    {
        public DataTable ListarCompetencias()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                string query = "SELECT id, nombre, fecha, lugar, categoria FROM COMPETENCIAS";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable ListarResultados()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                string query = @"SELECT r.id, c.nombre AS Competencia, a.nombre + ' ' + a.apellido AS Alumno, 
                                 r.estilo, r.tiempo, r.posicion 
                                 FROM RESULTADOS r
                                 INNER JOIN COMPETENCIAS c ON r.id_competencia = c.id
                                 INNER JOIN ALUMNOS a ON r.id_alumno = a.id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public int InsertarCompetencia(Competencia comp)
        {
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                string query = "INSERT INTO COMPETENCIAS (nombre, fecha, lugar, categoria) " +
                               "OUTPUT INSERTED.ID " +
                               "VALUES (@nombre, @fecha, @lugar, @categoria)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", comp.Nombre);
                    cmd.Parameters.AddWithValue("@fecha", comp.Fecha);
                    cmd.Parameters.AddWithValue("@lugar", comp.Lugar);
                    cmd.Parameters.AddWithValue("@categoria", comp.Categoria);

                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public bool InsertarResultado(Resultado res)
        {
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                string query = "INSERT INTO RESULTADOS (id_competencia, id_alumno, estilo, tiempo, posicion) " +
                               "VALUES (@id_comp, @id_alumno, @estilo, @tiempo, @posicion)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_comp", res.IdCompetencia);
                    cmd.Parameters.AddWithValue("@id_alumno", res.IdAlumno);
                    cmd.Parameters.AddWithValue("@estilo", res.Estilo);
                    cmd.Parameters.AddWithValue("@tiempo", res.Tiempo);
                    cmd.Parameters.AddWithValue("@posicion", res.Posicion);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}

