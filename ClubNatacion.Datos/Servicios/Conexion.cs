using System.Data.SqlClient;

namespace ClubNatacion.Datos.Servicios
{
    public class Conexion
    {
        private static readonly string cadenaConexion = "Server=.;Database=clubnatacion2_0;Integrated Security=true;TrustServerCertificate=True;";
    

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}

