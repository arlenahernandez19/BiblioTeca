namespace BiblioTeca.Datos
{
    public interface IRepositorio<T>
    {
        void Agregar(T entidad);
        void Actualizar(T entidad);
        void Eliminar(int id);
        T? ObtenerPorId(int id);
        List<T> ObtenerTodos();
    }
}