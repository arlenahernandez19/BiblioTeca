
using BiblioTeca.Entidades;
using Microsoft.Data.SqlClient;

namespace BiblioTeca.Datos
{
    public class AutorRepositorio : IRepositorio<Autor>
    {
        public void Agregar(Autor autor)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "INSERT INTO Autores (Nombre, Nacionalidad) VALUES (@nombre, @nacionalidad)", conexion);
            comando.Parameters.AddWithValue("@nombre", autor.Nombre);
            comando.Parameters.AddWithValue("@nacionalidad", autor.Nacionalidad);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public void Actualizar(Autor autor)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "UPDATE Autores SET Nombre = @nombre, Nacionalidad = @nacionalidad WHERE IdAutor = @id", conexion);
            comando.Parameters.AddWithValue("@nombre", autor.Nombre);
            comando.Parameters.AddWithValue("@nacionalidad", autor.Nacionalidad);
            comando.Parameters.AddWithValue("@id", autor.IdAutor);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "DELETE FROM Autores WHERE IdAutor = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public Autor? ObtenerPorId(int id)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "SELECT IdAutor, Nombre, Nacionalidad FROM Autores WHERE IdAutor = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            return lector.Read() ? LeerAutor(lector) : null;
        }

        public List<Autor> ObtenerTodos()
        {
            var autores = new List<Autor>();
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "SELECT IdAutor, Nombre, Nacionalidad FROM Autores ORDER BY Nombre", conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                autores.Add(LeerAutor(lector));
            return autores;
        }

        private static Autor LeerAutor(SqlDataReader lector)
        {
            return new Autor
            {
                IdAutor = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Nacionalidad = lector.IsDBNull(2) ? string.Empty : lector.GetString(2)
            };
        }
    }
}