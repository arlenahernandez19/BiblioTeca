using BiblioTeca.Datos;
using BiblioTeca.Entidades;

namespace BiblioTeca.Negocio
{
    public class PrestamoNegocio
    {
        private const int MaxLibrosPorLector = 3;
        private const int DiasDePrestamo = 7;

        private readonly PrestamoRepositorio _prestamos = new();
        private readonly LectorRepositorio _lectores = new();
        private readonly LibroRepositorio _libros = new();

        public void Prestar(int idLector, int idLibro)
        {
            var lector = _lectores.ObtenerPorId(idLector)
                ?? throw new InvalidOperationException("El lector no existe.");
            var libro = _libros.ObtenerPorId(idLibro)
                ?? throw new InvalidOperationException("El libro no existe.");

            if (lector.MultaPendiente > 0)
                throw new InvalidOperationException("El lector tiene una multa pendiente.");

            if (libro.Disponibles <= 0)
                throw new InvalidOperationException("No hay ejemplares disponibles de ese libro.");

            if (_prestamos.ContarActivosPorLector(idLector) >= MaxLibrosPorLector)
                throw new InvalidOperationException($"El lector ya tiene {MaxLibrosPorLector} libros prestados.");

            var hoy = DateTime.Today;
            var prestamo = new Prestamo
            {
                Lector = lector,
                Libro = libro,
                FechaPrestamo = hoy,
                FechaLimite = hoy.AddDays(DiasDePrestamo)
            };
            _prestamos.RegistrarPrestamo(prestamo);
        }

        public decimal Devolver(int idPrestamo)
        {
            var prestamo = _prestamos.ObtenerPorId(idPrestamo)
                ?? throw new InvalidOperationException("El préstamo no existe.");

            if (!prestamo.EstaActivo)
                throw new InvalidOperationException("Ese préstamo ya fue devuelto.");

            var hoy = DateTime.Today;
            decimal multa = prestamo.CalcularMulta(hoy);
            _prestamos.RegistrarDevolucion(idPrestamo, hoy, multa);
            return multa;
        }

        public List<Prestamo> ListarActivos() => _prestamos.ObtenerActivos();

        public List<Prestamo> ListarTodos() => _prestamos.ObtenerTodos();

        public List<Prestamo> ListarVencidos()
        {
            return _prestamos.ObtenerActivos()
                .Where(p => p.FechaLimite.Date < DateTime.Today)
                .ToList();
        }
    }
}