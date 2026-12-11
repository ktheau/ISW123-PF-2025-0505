using ClubNatacion.Entidades.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Datos.Servicios
{
    public class AlumnoDatos
    {
        public DataTable ListarAlumnos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                string query = "SELECT id, nombre, apellido, edad, categoria, telefono, correo, fecha_inscripcion, pago_inscripcion FROM ALUMNOS";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public bool InsertarAlumno(Alumno alumno)
        {
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                string query = "INSERT INTO ALUMNOS (nombre, apellido, edad, categoria, telefono, correo, fecha_inscripcion, pago_inscripcion) " +
                               "VALUES (@nombre, @apellido, @edad, @categoria, @telefono, @correo, @fecha, @pago)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", alumno.Nombre);
                    cmd.Parameters.AddWithValue("@apellido", alumno.Apellido);
                    cmd.Parameters.AddWithValue("@edad", alumno.Edad);
                    cmd.Parameters.AddWithValue("@categoria", alumno.Categoria);
                    cmd.Parameters.AddWithValue("@telefono", alumno.Telefono);
                    cmd.Parameters.AddWithValue("@correo", alumno.Correo);
                    cmd.Parameters.AddWithValue("@fecha", alumno.FechaInscripcion);
                    cmd.Parameters.AddWithValue("@pago", alumno.PagoInscripcion);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool EliminarAlumnoPorNombre(string nombreCompleto)
        {
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                string query = "DELETE FROM ALUMNOS WHERE (nombre + ' ' + apellido) = @nombreCompleto";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombreCompleto", nombreCompleto);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
