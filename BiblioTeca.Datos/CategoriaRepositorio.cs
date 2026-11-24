using BiblioTeca.Entidades;
using Microsoft.Data.SqlClient;

namespace BiblioTeca.Datos
{
    public class CategoriaRepositorio : IRepositorio<Categoria>
    {
        public void Agregar(Categoria categoria)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "INSERT INTO Categorias (Nombre) VALUES (@nombre)", conexion);
            comando.Parameters.AddWithValue("@nombre", categoria.Nombre);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public void Actualizar(Categoria categoria)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "UPDATE Categorias SET Nombre = @nombre WHERE IdCategoria = @id", conexion);
            comando.Parameters.AddWithValue("@nombre", categoria.Nombre);
            comando.Parameters.AddWithValue("@id", categoria.IdCategoria);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "DELETE FROM Categorias WHERE IdCategoria = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public Categoria? ObtenerPorId(int id)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "SELECT IdCategoria, Nombre FROM Categorias WHERE IdCategoria = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            return lector.Read() ? LeerCategoria(lector) : null;
        }

        public List<Categoria> ObtenerTodos()
        {
            var categorias = new List<Categoria>();
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "SELECT IdCategoria, Nombre FROM Categorias ORDER BY Nombre", conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                categorias.Add(LeerCategoria(lector));
            return categorias;
        }

        private static Categoria LeerCategoria(SqlDataReader lector)
        {
            return new Categoria
            {
                IdCategoria = lector.GetInt32(0),
                Nombre = lector.GetString(1)
            };
        }
    }
}