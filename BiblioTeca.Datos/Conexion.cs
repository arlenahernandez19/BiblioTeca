using Microsoft.Data.SqlClient;

namespace BiblioTeca.Datos
{
    public static class Conexion
    {
        private const string CadenaConexion =
            "Server=localhost\\SQLEXPRESS;Database=BiblioTeca;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(CadenaConexion);
        }
    }
}