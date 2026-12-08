using Microsoft.Data.SqlClient;

namespace VinkEduAdmin
{
    public class Conexion
    {
        private string cadena = "Server=localhost;Database=VinkEduJSQ;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}