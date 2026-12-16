using System.Net.Mail;
using BiblioTeca.Datos;
using BiblioTeca.Entidades;

namespace BiblioTeca.Negocio
{
    public class LectorNegocio
    {
        private readonly LectorRepositorio _lectores = new();
        private readonly PrestamoRepositorio _prestamos = new();

        public void Registrar(string nombre, string telefono, string correo, string credencial)
        {
            var lector = ConstruirLector(0, nombre, telefono, correo, credencial);
            ValidarCredencialUnica(lector.NumeroCredencial, 0);
            _lectores.Agregar(lector);
        }

        public void Modificar(int id, string nombre, string telefono, string correo, string credencial)
        {
            var existente = _lectores.ObtenerPorId(id)
                ?? throw new InvalidOperationException("El lector no existe.");

            var lector = ConstruirLector(id, nombre, telefono, correo, credencial);
            ValidarCredencialUnica(lector.NumeroCredencial, id);
            lector.MultaPendiente = existente.MultaPendiente;
            _lectores.Actualizar(lector);
        }

        public void Eliminar(int id)
        {
            var lector = _lectores.ObtenerPorId(id)
                ?? throw new InvalidOperationException("El lector no existe.");

            if (lector.MultaPendiente > 0)
                throw new InvalidOperationException("No se puede eliminar un lector con multa pendiente.");

            if (_prestamos.LectorTienePrestamos(id))
                throw new InvalidOperationException("No se puede eliminar un lector que tiene préstamos registrados.");

            _lectores.Eliminar(id);
        }

        public void PagarMulta(int id)
        {
            var lector = _lectores.ObtenerPorId(id)
                ?? throw new InvalidOperationException("El lector no existe.");

            lector.MultaPendiente = 0;
            _lectores.Actualizar(lector);
        }

        public List<Lector> Listar() => _lectores.ObtenerTodos();

        public List<Lector> Buscar(string texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? _lectores.ObtenerTodos() : _lectores.Buscar(texto.Trim());
        }

        private static Lector ConstruirLector(int id, string nombre, string telefono, string correo, string credencial)
        {
            string tel = (telefono ?? string.Empty).Trim();
            string mail = (correo ?? string.Empty).Trim();

            if (tel.Length > 0 && (tel.Length != 10 || !tel.All(char.IsDigit)))
                throw new ArgumentException("El teléfono debe tener 10 dígitos.");

            if (mail.Length > 0 && !(MailAddress.TryCreate(mail, out var direccion) && direccion.Address == mail))
                throw new ArgumentException("El correo no tiene un formato válido.");

            return new Lector
            {
                Id = id,
                Nombre = nombre,
                Telefono = tel,
                Correo = mail,
                NumeroCredencial = credencial
            };
        }

        private void ValidarCredencialUnica(string credencial, int idExcluido)
        {
            bool repetida = _lectores.ObtenerTodos().Any(l =>
                l.Id != idExcluido &&
                string.Equals(l.NumeroCredencial, credencial, StringComparison.OrdinalIgnoreCase));

            if (repetida)
                throw new InvalidOperationException("Ya existe un lector con ese número de credencial.");
        }
    }
}