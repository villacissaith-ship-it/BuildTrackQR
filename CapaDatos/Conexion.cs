using System.Data.SqlClient;

namespace CapaDatos
{
    public class Conexion
    {
        // Ajusta el nombre del servidor si tu instancia es distinta
        private static readonly string cadena =
            @"Data Source=THEVICTOROG\SQLEXPRESS;Initial Catalog=BuildTrackDB;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}
