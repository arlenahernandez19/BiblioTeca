using BiblioTeca.Datos;
using BiblioTeca.Entidades;

namespace BiblioTeca.Negocio
{
    public class AutorNegocio
    {
        private readonly AutorRepositorio _autores = new();
        private readonly LibroRepositorio _libros = new();

        public void Registrar(string nombre, string nacionalidad)
        {
            var autor = new Autor { Nombre = nombre, Nacionalidad = nacionalidad?.Trim() ?? string.Empty };
            _autores.Agregar(autor);
        }

        public void Modificar(int id, string nombre, string nacionalidad)
        {
            var autor = _autores.ObtenerPorId(id)
                ?? throw new InvalidOperationException("El autor no existe.");
            autor.Nombre = nombre;
            autor.Nacionalidad = nacionalidad?.Trim() ?? string.Empty;
            _autores.Actualizar(autor);
        }

        public void Eliminar(int id)
        {
            if (_libros.ObtenerTodos().Any(l => l.Autor?.IdAutor == id))
                throw new InvalidOperationException("No se puede eliminar un autor que tiene libros registrados.");
            _autores.Eliminar(id);
        }

        public List<Autor> Listar() => _autores.ObtenerTodos();
    }
}