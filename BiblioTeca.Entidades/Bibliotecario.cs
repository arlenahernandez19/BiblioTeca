namespace BiblioTeca.Entidades
{
    public class Bibliotecario : Persona
    {
        public string Usuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;

        public override string ObtenerResumen()
        {
            return $"Bibliotecario {Nombre} (usuario {Usuario})";
        }
    }
}