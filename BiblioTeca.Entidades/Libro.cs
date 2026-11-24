namespace BiblioTeca.Entidades
{
    public class Libro
    {
        private string _titulo = string.Empty;
        private int _ejemplares;
        private int _disponibles;

        public int IdLibro { get; set; }

        public string Titulo
        {
            get => _titulo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El título no puede estar vacío.");
                _titulo = value.Trim();
            }
        }

        public string ISBN { get; set; } = string.Empty;

        public int Ejemplares
        {
            get => _ejemplares;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Los ejemplares no pueden ser negativos.");
                _ejemplares = value;
            }
        }

        public int Disponibles
        {
            get => _disponibles;
            set
            {
                if (value < 0 || value > _ejemplares)
                    throw new ArgumentException("Los disponibles deben estar entre 0 y el total de ejemplares.");
                _disponibles = value;
            }
        }

        public Autor? Autor { get; set; }
        public Categoria? Categoria { get; set; }
    }
}