namespace BiblioTeca.Entidades
{
    public class Autor
    {
        private string _nombre = string.Empty;

        public int IdAutor { get; set; }

        public string Nombre
        {
            get => _nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre del autor no puede estar vacío.");
                _nombre = value.Trim();
            }
        }

        public string Nacionalidad { get; set; } = string.Empty;
    }
}