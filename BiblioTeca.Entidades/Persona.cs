namespace BiblioTeca.Entidades
{
    public abstract class Persona
    {
        private string _nombre = string.Empty;

        public int Id { get; set; }

        public string Nombre
        {
            get => _nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío.");
                _nombre = value.Trim();
            }
        }

        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;

        public abstract string ObtenerResumen();
    }
}