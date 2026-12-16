using BiblioTeca.Datos;
using BiblioTeca.Entidades;

namespace BiblioTeca.Negocio
{
    public class LibroNegocio
    {
        private readonly LibroRepositorio _libros = new();
        private readonly PrestamoRepositorio _prestamos = new();

        public void Registrar(string titulo, string isbn, int ejemplares, Autor autor, Categoria categoria)
        {
            ValidarISBN(isbn);
            if (_libros.ObtenerTodos().Any(l => l.ISBN == isbn.Trim()))
                throw new InvalidOperationException("Ya existe un libro con ese ISBN.");

            var libro = new Libro
            {
                Titulo = titulo,
                ISBN = isbn.Trim(),
                Ejemplares = ejemplares,
                Disponibles = ejemplares,
                Autor = autor,
                Categoria = categoria
            };
            _libros.Agregar(libro);
        }

        public void Modificar(int id, string titulo, string isbn, int ejemplares, Autor autor, Categoria categoria)
        {
            ValidarISBN(isbn);
            var libro = _libros.ObtenerPorId(id)
                ?? throw new InvalidOperationException("El libro no existe.");

            int prestados = libro.Ejemplares - libro.Disponibles;
            if (ejemplares < prestados)
                throw new InvalidOperationException("Los ejemplares no pueden ser menos que los que están prestados.");

            libro.Titulo = titulo;
            libro.ISBN = isbn.Trim();
            libro.Ejemplares = ejemplares;
            libro.Disponibles = ejemplares - prestados;
            libro.Autor = autor;
            libro.Categoria = categoria;
            _libros.Actualizar(libro);
        }

        public void Eliminar(int id)
        {
            if (_prestamos.LibroTienePrestamos(id))
                throw new InvalidOperationException("No se puede eliminar un libro que tiene préstamos registrados.");

            _libros.Eliminar(id);
        }

        public List<Libro> Listar() => _libros.ObtenerTodos();

        public List<Libro> Buscar(string texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? _libros.ObtenerTodos() : _libros.Buscar(texto.Trim());
        }

        private static void ValidarISBN(string isbn)
        {
            string limpio = (isbn ?? string.Empty).Replace("-", "").Trim();
            if (!(limpio.Length == 10 || limpio.Length == 13) || !limpio.All(char.IsDigit))
                throw new ArgumentException("El ISBN debe tener 10 o 13 dígitos.");
        }
    }
}