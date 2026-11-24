using BiblioTeca.Entidades;
using Microsoft.Data.SqlClient;

namespace BiblioTeca.Datos
{
    public class LibroRepositorio : IRepositorio<Libro>
    {
        private const string ConsultaBase = @"
            SELECT l.IdLibro, l.Titulo, l.ISBN, l.Ejemplares, l.Disponibles,
                   a.IdAutor, a.Nombre, a.Nacionalidad,
                   c.IdCategoria, c.Nombre
            FROM Libros l
            INNER JOIN Autores a ON l.IdAutor = a.IdAutor
            INNER JOIN Categorias c ON l.IdCategoria = c.IdCategoria";

        public void Agregar(Libro libro)
        {
            ValidarRelaciones(libro);
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "INSERT INTO Libros (Titulo, ISBN, Ejemplares, Disponibles, IdAutor, IdCategoria) " +
                "VALUES (@titulo, @isbn, @ejemplares, @disponibles, @idAutor, @idCategoria)", conexion);
            AgregarParametros(comando, libro);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public void Actualizar(Libro libro)
        {
            ValidarRelaciones(libro);
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "UPDATE Libros SET Titulo = @titulo, ISBN = @isbn, Ejemplares = @ejemplares, " +
                "Disponibles = @disponibles, IdAutor = @idAutor, IdCategoria = @idCategoria " +
                "WHERE IdLibro = @id", conexion);
            AgregarParametros(comando, libro);
            comando.Parameters.AddWithValue("@id", libro.IdLibro);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "DELETE FROM Libros WHERE IdLibro = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        public Libro? ObtenerPorId(int id)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(ConsultaBase + " WHERE l.IdLibro = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            return lector.Read() ? LeerLibro(lector) : null;
        }

        public List<Libro> ObtenerTodos()
        {
            var libros = new List<Libro>();
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(ConsultaBase + " ORDER BY l.Titulo", conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                libros.Add(LeerLibro(lector));
            return libros;
        }

        // RF-04: busca por título, autor, categoría o ISBN
        public List<Libro> Buscar(string texto)
        {
            var libros = new List<Libro>();
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                ConsultaBase +
                " WHERE l.Titulo LIKE @texto OR a.Nombre LIKE @texto " +
                "OR c.Nombre LIKE @texto OR l.ISBN LIKE @texto ORDER BY l.Titulo", conexion);
            comando.Parameters.AddWithValue("@texto", "%" + texto + "%");
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                libros.Add(LeerLibro(lector));
            return libros;
        }

        private static void ValidarRelaciones(Libro libro)
        {
            if (libro.Autor is null || libro.Categoria is null)
                throw new ArgumentException("El libro debe tener autor y categoría.");
        }

        private static void AgregarParametros(SqlCommand comando, Libro libro)
        {
            comando.Parameters.AddWithValue("@titulo", libro.Titulo);
            comando.Parameters.AddWithValue("@isbn", libro.ISBN);
            comando.Parameters.AddWithValue("@ejemplares", libro.Ejemplares);
            comando.Parameters.AddWithValue("@disponibles", libro.Disponibles);
            comando.Parameters.AddWithValue("@idAutor", libro.Autor!.IdAutor);
            comando.Parameters.AddWithValue("@idCategoria", libro.Categoria!.IdCategoria);
        }

        private static Libro LeerLibro(SqlDataReader lector)
        {
            return new Libro
            {
                IdLibro = lector.GetInt32(0),
                Titulo = lector.GetString(1),
                ISBN = lector.GetString(2),
                Ejemplares = lector.GetInt32(3),
                Disponibles = lector.GetInt32(4),
                Autor = new Autor
                {
                    IdAutor = lector.GetInt32(5),
                    Nombre = lector.GetString(6),
                    Nacionalidad = lector.IsDBNull(7) ? string.Empty : lector.GetString(7)
                },
                Categoria = new Categoria
                {
                    IdCategoria = lector.GetInt32(8),
                    Nombre = lector.GetString(9)
                }
            };
        }
    }
}