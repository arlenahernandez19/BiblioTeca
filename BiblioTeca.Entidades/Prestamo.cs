namespace BiblioTeca.Entidades
{
    public class Prestamo
    {
        public const decimal MultaPorDia = 5m;

        public int IdPrestamo { get; set; }
        public Lector? Lector { get; set; }
        public Libro? Libro { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaLimite { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public decimal Multa { get; set; }

        public bool EstaActivo => FechaDevolucion is null;

        public decimal CalcularMulta(DateTime fechaDevolucion)
        {
            int diasRetraso = (fechaDevolucion.Date - FechaLimite.Date).Days;
            return diasRetraso > 0 ? diasRetraso * MultaPorDia : 0m;
        }
    }
}