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
    public class MensualidadDatos
    {
        public DataTable ListarMensualidades()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                string query = @"SELECT m.id, a.nombre + ' ' + a.apellido AS Alumno, 
                                 m.mes, m.anio, m.monto, m.estado, m.fecha_pago 
                                 FROM MENSUALIDADES m 
                                 INNER JOIN ALUMNOS a ON m.id_alumno = a.id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public bool InsertarMensualidad(Mensualidad m)
        {
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                string query = "INSERT INTO MENSUALIDADES (id_alumno, mes, anio, monto, estado, fecha_pago) " +
                               "VALUES (@id_alumno, @mes, @anio, @monto, @estado, @fecha)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_alumno", m.IdAlumno);
                    cmd.Parameters.AddWithValue("@mes", m.Mes);
                    cmd.Parameters.AddWithValue("@anio", m.Anio);
                    cmd.Parameters.AddWithValue("@monto", m.Monto);
                    cmd.Parameters.AddWithValue("@estado", m.Estado);
                    cmd.Parameters.AddWithValue("@fecha", m.FechaPago ?? (object)DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}