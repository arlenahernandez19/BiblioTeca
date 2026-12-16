using BiblioTeca.Entidades;
using Microsoft.Data.SqlClient;

namespace BiblioTeca.Datos
{
    public class PrestamoRepositorio
    {
        private const string ConsultaBase = @"
            SELECT p.IdPrestamo, p.FechaPrestamo, p.FechaLimite, p.FechaDevolucion, p.Multa,
                   l.IdLector, l.Nombre, l.Telefono, l.Correo, l.NumeroCredencial, l.MultaPendiente,
                   b.IdLibro, b.Titulo, b.ISBN, b.Ejemplares, b.Disponibles
            FROM Prestamos p
            INNER JOIN Lectores l ON p.IdLector = l.IdLector
            INNER JOIN Libros b ON p.IdLibro = b.IdLibro";

        public void RegistrarPrestamo(Prestamo prestamo)
        {
            using var conexion = Conexion.ObtenerConexion();
            conexion.Open();
            using var transaccion = conexion.BeginTransaction();
            try
            {
                using (var descontar = new SqlCommand(
                    "UPDATE Libros SET Disponibles = Disponibles - 1 WHERE IdLibro = @idLibro AND Disponibles > 0",
                    conexion, transaccion))
                {
                    descontar.Parameters.AddWithValue("@idLibro", prestamo.Libro!.IdLibro);
                    if (descontar.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("No hay ejemplares disponibles de ese libro.");
                }

                using (var insertar = new SqlCommand(
                    "INSERT INTO Prestamos (IdLector, IdLibro, FechaPrestamo, FechaLimite) " +
                    "VALUES (@idLector, @idLibro, @fechaPrestamo, @fechaLimite)", conexion, transaccion))
                {
                    insertar.Parameters.AddWithValue("@idLector", prestamo.Lector!.Id);
                    insertar.Parameters.AddWithValue("@idLibro", prestamo.Libro!.IdLibro);
                    insertar.Parameters.AddWithValue("@fechaPrestamo", prestamo.FechaPrestamo.Date);
                    insertar.Parameters.AddWithValue("@fechaLimite", prestamo.FechaLimite.Date);
                    insertar.ExecuteNonQuery();
                }

                transaccion.Commit();
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }

        public void RegistrarDevolucion(int idPrestamo, DateTime fechaDevolucion, decimal multa)
        {
            using var conexion = Conexion.ObtenerConexion();
            conexion.Open();
            using var transaccion = conexion.BeginTransaction();
            try
            {
                int idLector;
                int idLibro;

                using (var buscar = new SqlCommand(
                    "SELECT IdLector, IdLibro FROM Prestamos WHERE IdPrestamo = @id AND FechaDevolucion IS NULL",
                    conexion, transaccion))
                {
                    buscar.Parameters.AddWithValue("@id", idPrestamo);
                    using var lector = buscar.ExecuteReader();
                    if (!lector.Read())
                        throw new InvalidOperationException("El préstamo no existe o ya fue devuelto.");
                    idLector = lector.GetInt32(0);
                    idLibro = lector.GetInt32(1);
                }

                using (var cerrar = new SqlCommand(
                    "UPDATE Prestamos SET FechaDevolucion = @fecha, Multa = @multa WHERE IdPrestamo = @id",
                    conexion, transaccion))
                {
                    cerrar.Parameters.AddWithValue("@fecha", fechaDevolucion.Date);
                    cerrar.Parameters.AddWithValue("@multa", multa);
                    cerrar.Parameters.AddWithValue("@id", idPrestamo);
                    cerrar.ExecuteNonQuery();
                }

                using (var devolverEjemplar = new SqlCommand(
                    "UPDATE Libros SET Disponibles = Disponibles + 1 WHERE IdLibro = @idLibro",
                    conexion, transaccion))
                {
                    devolverEjemplar.Parameters.AddWithValue("@idLibro", idLibro);
                    devolverEjemplar.ExecuteNonQuery();
                }

                using (var cobrar = new SqlCommand(
                    "UPDATE Lectores SET MultaPendiente = MultaPendiente + @multa WHERE IdLector = @idLector",
                    conexion, transaccion))
                {
                    cobrar.Parameters.AddWithValue("@multa", multa);
                    cobrar.Parameters.AddWithValue("@idLector", idLector);
                    cobrar.ExecuteNonQuery();
                }

                transaccion.Commit();
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }

        public Prestamo? ObtenerPorId(int id)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(ConsultaBase + " WHERE p.IdPrestamo = @id", conexion);
            comando.Parameters.AddWithValue("@id", id);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            return lector.Read() ? LeerPrestamo(lector) : null;
        }

        public List<Prestamo> ObtenerActivos()
        {
            return Consultar(ConsultaBase + " WHERE p.FechaDevolucion IS NULL ORDER BY p.FechaLimite");
        }

        public List<Prestamo> ObtenerTodos()
        {
            return Consultar(ConsultaBase + " ORDER BY p.FechaPrestamo DESC, p.IdPrestamo DESC");
        }

        public int ContarActivosPorLector(int idLector)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "SELECT COUNT(*) FROM Prestamos WHERE IdLector = @id AND FechaDevolucion IS NULL", conexion);
            comando.Parameters.AddWithValue("@id", idLector);
            conexion.Open();
            return (int)comando.ExecuteScalar()!;
        }

        public bool LectorTienePrestamos(int idLector)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "SELECT COUNT(*) FROM Prestamos WHERE IdLector = @id", conexion);
            comando.Parameters.AddWithValue("@id", idLector);
            conexion.Open();
            return (int)comando.ExecuteScalar()! > 0;
        }

        public bool LibroTienePrestamos(int idLibro)
        {
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(
                "SELECT COUNT(*) FROM Prestamos WHERE IdLibro = @id", conexion);
            comando.Parameters.AddWithValue("@id", idLibro);
            conexion.Open();
            return (int)comando.ExecuteScalar()! > 0;
        }

        private static List<Prestamo> Consultar(string sql)
        {
            var prestamos = new List<Prestamo>();
            using var conexion = Conexion.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                prestamos.Add(LeerPrestamo(lector));
            return prestamos;
        }

        private static Prestamo LeerPrestamo(SqlDataReader r)
        {
            return new Prestamo
            {
                IdPrestamo = r.GetInt32(0),
                FechaPrestamo = r.GetDateTime(1),
                FechaLimite = r.GetDateTime(2),
                FechaDevolucion = r.IsDBNull(3) ? null : r.GetDateTime(3),
                Multa = r.GetDecimal(4),
                Lector = new Lector
                {
                    Id = r.GetInt32(5),
                    Nombre = r.GetString(6),
                    Telefono = r.IsDBNull(7) ? string.Empty : r.GetString(7),
                    Correo = r.IsDBNull(8) ? string.Empty : r.GetString(8),
                    NumeroCredencial = r.GetString(9),
                    MultaPendiente = r.GetDecimal(10)
                },
                Libro = new Libro
                {
                    IdLibro = r.GetInt32(11),
                    Titulo = r.GetString(12),
                    ISBN = r.GetString(13),
                    Ejemplares = r.GetInt32(14),
                    Disponibles = r.GetInt32(15)
                }
            };
        }
    }
}