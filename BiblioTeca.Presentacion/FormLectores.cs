using BiblioTeca.Entidades;
using BiblioTeca.Negocio;

namespace BiblioTeca.Presentacion
{
    public class FormLectores : Form
    {
        private readonly LectorNegocio _lectores = new();
        private int? _idSeleccionado;

        private readonly TextBox txtBuscar = new() { Width = 380, PlaceholderText = "Nombre, credencial o correo" };
        private readonly Button btnBuscar = new() { Text = "Buscar", AutoSize = true };
        private readonly Button btnTodos = new() { Text = "Ver todos", AutoSize = true };
        private readonly DataGridView grid = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        private readonly TextBox txtNombre = new() { Width = 200 };
        private readonly TextBox txtTelefono = new() { Width = 110 };
        private readonly TextBox txtCorreo = new() { Width = 200 };
        private readonly TextBox txtCredencial = new() { Width = 90 };
        private readonly Button btnAgregar = new() { Text = "Agregar lector", AutoSize = true };
        private readonly Button btnModificar = new() { Text = "Modificar seleccionado", AutoSize = true };
        private readonly Button btnEliminar = new() { Text = "Eliminar seleccionado", AutoSize = true };
        private readonly Button btnLimpiar = new() { Text = "Limpiar", AutoSize = true };

        public FormLectores()
        {
            Text = "BiblioTeca - Lectores";
            Width = 1000;
            Height = 600;
            StartPosition = FormStartPosition.CenterParent;

            var panelBusqueda = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8) };
            panelBusqueda.Controls.AddRange(new Control[] { Etiqueta("Buscar:"), txtBuscar, btnBuscar, btnTodos });

            var panelInferior = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 120, Padding = new Padding(8) };
            panelInferior.Controls.AddRange(new Control[]
            {
                Etiqueta("Nombre:"), txtNombre, Etiqueta("Teléfono:"), txtTelefono,
                Etiqueta("Correo:"), txtCorreo, Etiqueta("Credencial:"), txtCredencial,
                btnAgregar, btnModificar, btnEliminar, btnLimpiar
            });

            Controls.Add(grid);
            Controls.Add(panelInferior);
            Controls.Add(panelBusqueda);

            AcceptButton = btnBuscar;

            btnBuscar.Click += (s, e) => Ejecutar(() => Mostrar(_lectores.Buscar(txtBuscar.Text)));
            btnTodos.Click += (s, e) => Ejecutar(() => { txtBuscar.Clear(); Mostrar(_lectores.Listar()); });
            btnAgregar.Click += (s, e) => Ejecutar(Agregar);
            btnModificar.Click += (s, e) => Ejecutar(Modificar);
            btnEliminar.Click += (s, e) => Ejecutar(Eliminar);
            btnLimpiar.Click += (s, e) => Limpiar();
            grid.CellClick += (s, e) => { if (e.RowIndex >= 0) CargarSeleccion(); };

            Load += (s, e) => Ejecutar(() => Mostrar(_lectores.Listar()));
        }

        private void Agregar()
        {
            _lectores.Registrar(txtNombre.Text, txtTelefono.Text, txtCorreo.Text, txtCredencial.Text);
            Limpiar();
            Mostrar(_lectores.Listar());
        }

        private void Modificar()
        {
            if (_idSeleccionado is null)
                throw new InvalidOperationException("Selecciona un lector de la tabla.");

            _lectores.Modificar(_idSeleccionado.Value, txtNombre.Text, txtTelefono.Text, txtCorreo.Text, txtCredencial.Text);
            Limpiar();
            Mostrar(_lectores.Listar());
        }

        private void Eliminar()
        {
            if (_idSeleccionado is null)
                throw new InvalidOperationException("Selecciona un lector de la tabla.");

            var respuesta = MessageBox.Show("¿Eliminar el lector seleccionado?", "BiblioTeca",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            _lectores.Eliminar(_idSeleccionado.Value);
            Limpiar();
            Mostrar(_lectores.Listar());
        }

        private void CargarSeleccion()
        {
            if (grid.CurrentRow is null) return;

            var fila = grid.CurrentRow;
            _idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString();
            txtCorreo.Text = fila.Cells["Correo"].Value?.ToString();
            txtCredencial.Text = fila.Cells["Credencial"].Value?.ToString();
        }

        private void Limpiar()
        {
            _idSeleccionado = null;
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtCredencial.Clear();
            grid.ClearSelection();
        }

        private void Mostrar(List<Lector> lectores)
        {
            grid.DataSource = lectores.Select(l => new
            {
                l.Id,
                l.Nombre,
                l.Telefono,
                l.Correo,
                Credencial = l.NumeroCredencial,
                Multa = l.MultaPendiente
            }).ToList();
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