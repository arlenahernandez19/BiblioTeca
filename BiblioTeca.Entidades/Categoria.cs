namespace BiblioTeca.Entidades
{
    public class Categoria
    {
        private string _nombre = string.Empty;

        public int IdCategoria { get; set; }

        public string Nombre
        {
            get => _nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre de la categoría no puede estar vacío.");
                _nombre = value.Trim();
            }
        }
    }
}