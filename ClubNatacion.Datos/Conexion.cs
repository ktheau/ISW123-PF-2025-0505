using Microsoft.Data.SqlClient;

namespace ClubNatacion.Datos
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

