using BiblioTeca.Entidades;
using BiblioTeca.Negocio;

namespace BiblioTeca.Presentacion
{
    public class FormPrestamos : Form
    {
        private enum Modo { Activos, Vencidos, Historial }

        private readonly PrestamoNegocio _prestamos = new();
        private readonly LectorNegocio _lectores = new();
        private readonly LibroNegocio _libros = new();
        private Modo _modo = Modo.Activos;

        private readonly ComboBox cmbLector = new() { Width = 320, DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true };
        private readonly ComboBox cmbLibro = new() { Width = 340, DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true };
        private readonly Button btnPrestar = new() { Text = "Prestar", AutoSize = true };

        private readonly Button btnActivos = new() { Text = "Préstamos activos", AutoSize = true };
        private readonly Button btnVencidos = new() { Text = "Vencidos", AutoSize = true };
        private readonly Button btnHistorial = new() { Text = "Historial", AutoSize = true };
        private readonly Button btnDevolver = new() { Text = "Devolver seleccionado", AutoSize = true };
        private readonly Button btnPagarMulta = new() { Text = "Pagar multa del lector", AutoSize = true };

        private readonly DataGridView grid = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        public FormPrestamos()
        {
            Text = "BiblioTeca - Préstamos y devoluciones";
            Width = 1100;
            Height = 650;
            StartPosition = FormStartPosition.CenterParent;

            var panelPrestar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(8) };
            panelPrestar.Controls.AddRange(new Control[]
            {
                Etiqueta("Lector:"), cmbLector, Etiqueta("Libro:"), cmbLibro, btnPrestar
            });

            var panelFiltros = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(8) };
            panelFiltros.Controls.AddRange(new Control[]
            {
                btnActivos, btnVencidos, btnHistorial, btnDevolver, btnPagarMulta
            });

            Controls.Add(grid);
            Controls.Add(panelFiltros);
            Controls.Add(panelPrestar);

            cmbLector.Format += (s, e) =>
            {
                if (e.ListItem is Lector l)
                    e.Value = $"{l.Nombre} ({l.NumeroCredencial})" +
                              (l.MultaPendiente > 0 ? $" - multa ${l.MultaPendiente:0.00}" : "");
            };
            cmbLibro.Format += (s, e) =>
            {
                if (e.ListItem is Libro b)
                    e.Value = $"{b.Titulo} (disponibles: {b.Disponibles})";
            };

            btnPrestar.Click += (s, e) => Ejecutar(Prestar);
            btnDevolver.Click += (s, e) => Ejecutar(Devolver);
            btnPagarMulta.Click += (s, e) => Ejecutar(PagarMulta);
            btnActivos.Click += (s, e) => Ejecutar(() => CambiarModo(Modo.Activos));
            btnVencidos.Click += (s, e) => Ejecutar(() => CambiarModo(Modo.Vencidos));
            btnHistorial.Click += (s, e) => Ejecutar(() => CambiarModo(Modo.Historial));

            Load += (s, e) => Ejecutar(Refrescar);
        }

        private void Prestar()
        {
            if (cmbLector.SelectedItem is not Lector lector || cmbLibro.SelectedItem is not Libro libro)
                throw new InvalidOperationException("Selecciona un lector y un libro.");

            _prestamos.Prestar(lector.Id, libro.IdLibro);

            MessageBox.Show("Préstamo registrado.", "BiblioTeca",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            _modo = Modo.Activos;
            Refrescar();
        }

        private void Devolver()
        {
            int id = ObtenerIdSeleccionado();
            decimal multa = _prestamos.Devolver(id);

            string mensaje = multa > 0
                ? $"Devolución registrada. Multa por retraso: ${multa:0.00}."
                : "Devolución registrada sin multa.";
            MessageBox.Show(mensaje, "BiblioTeca", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Refrescar();
        }

        private void PagarMulta()
        {
            if (cmbLector.SelectedItem is not Lector lector)
                throw new InvalidOperationException("Selecciona un lector de la lista.");

            if (lector.MultaPendiente <= 0)
                throw new InvalidOperationException("El lector seleccionado no tiene multa pendiente.");

            var respuesta = MessageBox.Show(
                $"¿Registrar el pago de ${lector.MultaPendiente:0.00} de {lector.Nombre}?",
                "BiblioTeca", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            _lectores.PagarMulta(lector.Id);
            Refrescar();
        }

        private int ObtenerIdSeleccionado()
        {
            if (grid.CurrentRow is null)
                throw new InvalidOperationException("Selecciona un préstamo de la tabla.");

            return Convert.ToInt32(grid.CurrentRow.Cells["IdPrestamo"].Value);
        }

        private void CambiarModo(Modo modo)
        {
            _modo = modo;
            MostrarPrestamos();
        }

        private void Refrescar()
        {
            cmbLector.DataSource = _lectores.Listar();
            cmbLibro.DataSource = _libros.Listar();
            MostrarPrestamos();
        }

        private void MostrarPrestamos()
        {
            List<Prestamo> lista = _modo switch
            {
                Modo.Vencidos => _prestamos.ListarVencidos(),
                Modo.Historial => _prestamos.ListarTodos(),
                _ => _prestamos.ListarActivos()
            };

            grid.DataSource = lista.Select(p => new
            {
                p.IdPrestamo,
                Lector = p.Lector?.Nombre,
                Libro = p.Libro?.Titulo,
                Prestamo = p.FechaPrestamo.ToString("dd/MM/yyyy"),
                Limite = p.FechaLimite.ToString("dd/MM/yyyy"),
                Devolucion = p.FechaDevolucion?.ToString("dd/MM/yyyy") ?? "",
                Estado = ObtenerEstado(p),
                p.Multa
            }).ToList();
        }

        private static string ObtenerEstado(Prestamo p)
        {
            if (p.FechaDevolucion is not null) return "Devuelto";
            return p.FechaLimite.Date < DateTime.Today ? "Vencido" : "Activo";
        }

        private static Label Etiqueta(string texto) =>
            new() { Text = texto, AutoSize = true, Margin = new Padding(8, 8, 2, 0) };

        private static void Ejecutar(Action accion)
        {
            try
            {
                accion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BiblioTeca", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}