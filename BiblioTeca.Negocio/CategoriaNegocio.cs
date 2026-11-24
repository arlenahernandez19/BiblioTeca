using BiblioTeca.Datos;
using BiblioTeca.Entidades;

namespace BiblioTeca.Negocio
{
    public class CategoriaNegocio
    {
        private readonly CategoriaRepositorio _categorias = new();
        private readonly LibroRepositorio _libros = new();

        public void Registrar(string nombre)
        {
            _categorias.Agregar(new Categoria { Nombre = nombre });
        }

        public void Modificar(int id, string nombre)
        {
            var categoria = _categorias.ObtenerPorId(id)
                ?? throw new InvalidOperationException("La categoría no existe.");
            categoria.Nombre = nombre;
            _categorias.Actualizar(categoria);
        }

        public void Eliminar(int id)
        {
            if (_libros.ObtenerTodos().Any(l => l.Categoria?.IdCategoria == id))
                throw new InvalidOperationException("No se puede eliminar una categoría que tiene libros registrados.");
            _categorias.Eliminar(id);
        }

        public List<Categoria> Listar() => _categorias.ObtenerTodos();
    }
}