using BiblioTeca.Entidades;
using Microsoft.Data.SqlClient;

namespace BiblioTeca.Datos
{
    public class LectorRepositorio : IRepositorio<Lector>
    {
        private const string ConsultaBase =
            "SELECT IdLector, Nombre, Telefono, Correo, NumeroCredencial, MultaPendiente FROM Lectores";

        public void Agregar(Lector lector)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "INSERT INTO Lectores (Nombre, Telefono, Correo, NumeroCredencial, MultaPendiente) " +
                "VALUES (@nombre, @telefono, @correo, @credencial, @multa)", conexion);
            AgregarParametros(comando, lector);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public void Actualizar(Lector lector)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "UPDATE Lectores SET Nombre = @nombre, Telefono = @telefono, Correo = @correo, " +
                "NumeroCredencial = @credencial, MultaPendiente = @multa WHERE IdLector = @id", conexion);
            AgregarParametros(comando, lector);
            comando.Parameters.AddWithValue("@id", lector.Id);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand("DELETE FROM Lectores WHERE IdLector = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public Lector? ObtenerPorId(int id)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(ConsultaBase + " WHERE IdLector = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            return lector.Read() ? LeerLector(lector) : null;
        }

        public List<Lector> ObtenerTodos()
        {
            var lectores = new List<Lector>();
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(ConsultaBase + " ORDER BY Nombre", conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                lectores.Add(LeerLector(lector));
            return lectores;
        }

        // Busca por nombre, credencial o correo
        public List<Lector> Buscar(string texto)
        {
            var lectores = new List<Lector>();
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                ConsultaBase +
                " WHERE Nombre LIKE @texto OR NumeroCredencial LIKE @texto OR Correo LIKE @texto ORDER BY Nombre",
                conexion);
            comando.Parameters.AddWithValue("@texto", "%" + texto + "%");
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                lectores.Add(LeerLector(lector));
            return lectores;
        }

        private static void AgregarParametros(SqlCommand comando, Lector lector)
        {
            comando.Parameters.AddWithValue("@nombre", lector.Nombre);
            comando.Parameters.AddWithValue("@telefono", lector.Telefono);
            comando.Parameters.AddWithValue("@correo", lector.Correo);
            comando.Parameters.AddWithValue("@credencial", lector.NumeroCredencial);
            comando.Parameters.AddWithValue("@multa", lector.MultaPendiente);
        }

        private static Lector LeerLector(SqlDataReader lector)
        {
            return new Lector
            {
                Id = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Telefono = lector.IsDBNull(2) ? string.Empty : lector.GetString(2),
                Correo = lector.IsDBNull(3) ? string.Empty : lector.GetString(3),
                NumeroCredencial = lector.GetString(4),
                MultaPendiente = lector.GetDecimal(5)
            };
        }
    }
}