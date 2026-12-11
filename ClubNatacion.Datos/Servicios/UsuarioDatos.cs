using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubNatacion.Entidades.Modelos;
namespace ClubNatacion.Datos.Servicios
{
    public class UsuarioDatos
    {
        public Usuario ValidarLogin(string username, string password)
        {
            Usuario usuario = null;

            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                string query = "SELECT id, username, password, rol FROM USUARIOS WHERE username=@u AND password=@p";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario = new Usuario
                            {
                                Id = (int)reader["id"],
                                Username = reader["username"].ToString(),
                                Password = reader["password"].ToString(),
                                Rol = reader["rol"].ToString()
                            };
                        }
                    }
                }
            }
            return usuario;
        }
    }
}