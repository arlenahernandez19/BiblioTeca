namespace BiblioTeca.Entidades
{
    public class Lector : Persona
    {
        private string _numeroCredencial = string.Empty;
        private decimal _multaPendiente;

        public string NumeroCredencial
        {
            get => _numeroCredencial;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El número de credencial no puede estar vacío.");
                _numeroCredencial = value.Trim();
            }
        }

        public decimal MultaPendiente
        {
            get => _multaPendiente;
            set
            {
                if (value < 0)
                    throw new ArgumentException("La multa no puede ser negativa.");
                _multaPendiente = value;
            }
        }

        public override string ObtenerResumen()
        {
            return $"Lector {Nombre} (credencial {NumeroCredencial})";
        }
    }
}