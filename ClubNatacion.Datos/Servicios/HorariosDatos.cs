using ClubNatacion.Datos.Servicios;
using ClubNatacion.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class HorarioDatos
{
    public DataTable ListarHorarios()
    {
        DataTable dt = new DataTable();
        using (SqlConnection conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            string query = @"SELECT h.id, a.nombre + ' ' + a.apellido AS Alumno, 
                                 h.dia_semana, h.hora_inicio, h.hora_fin, h.categoria 
                                 FROM HORARIOS h 
                                 INNER JOIN ALUMNOS a ON h.id_alumno = a.id";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }

    public bool InsertarHorario(Horario horario)
    {
        using (SqlConnection conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            string query = "INSERT INTO HORARIOS (id_alumno, dia_semana, hora_inicio, hora_fin, categoria) " +
                           "VALUES (@id_alumno, @dia, @inicio, @fin, @categoria)";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id_alumno", horario.IdAlumno);
                cmd.Parameters.AddWithValue("@dia", horario.DiaSemana);
                cmd.Parameters.AddWithValue("@inicio", horario.HoraInicio);
                cmd.Parameters.AddWithValue("@fin", horario.HoraFin);
                cmd.Parameters.AddWithValue("@categoria", horario.Categoria);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
