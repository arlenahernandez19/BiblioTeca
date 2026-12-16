using BiblioTeca.Entidades;
using BiblioTeca.Negocio;

namespace BiblioTeca.Presentacion
{
    public class FormCatalogo : Form
    {
        private readonly LibroNegocio _libros = new();
        private readonly AutorNegocio _autores = new();
        private readonly CategoriaNegocio _categorias = new();

        private readonly TextBox txtBuscar = new() { Width = 380, PlaceholderText = "Título, autor, categoría o ISBN" };
        private readonly Button btnBuscar = new() { Text = "Buscar", AutoSize = true };
        private readonly Button btnTodos = new() { Text = "Ver todos", AutoSize = true };
        private readonly Button btnLectores = new() { Text = "Lectores", AutoSize = true };
        private readonly Button btnPrestamos = new() { Text = "Préstamos", AutoSize = true };
        private readonly DataGridView grid = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        private readonly TextBox txtTitulo = new() { Width = 220 };
        private readonly TextBox txtIsbn = new() { Width = 130 };
        private readonly NumericUpDown numEjemplares = new() { Width = 60, Minimum = 1, Maximum = 999, Value = 1 };
        private readonly ComboBox cmbAutor = new() { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox cmbCategoria = new() { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button btnAgregar = new() { Text = "Agregar libro", AutoSize = true };
        private readonly Button btnEliminar = new() { Text = "Eliminar seleccionado", AutoSize = true };

        private readonly TextBox txtNuevoAutor = new() { Width = 180, PlaceholderText = "Nombre del autor" };
        private readonly TextBox txtNacionalidad = new() { Width = 120, PlaceholderText = "Nacionalidad" };
        private readonly Button btnNuevoAutor = new() { Text = "Agregar autor", AutoSize = true };
        private readonly Button btnEliminarAutor = new() { Text = "Eliminar autor", AutoSize = true };
        private readonly TextBox txtNuevaCategoria = new() { Width = 180, PlaceholderText = "Nombre de la categoría" };
        private readonly Button btnNuevaCategoria = new() { Text = "Agregar categoría", AutoSize = true };
        private readonly Button btnEliminarCategoria = new() { Text = "Eliminar categoría", AutoSize = true };

        public FormCatalogo()
        {
            Text = "BiblioTeca - Catálogo de libros";
            Width = 1050;
            Height = 650;
            StartPosition = FormStartPosition.CenterScreen;

            var panelBusqueda = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8) };
            panelBusqueda.Controls.AddRange(new Control[] { Etiqueta("Buscar:"), txtBuscar, btnBuscar, btnTodos, btnLectores, btnPrestamos });

            var panelInferior = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 170, Padding = new Padding(8) };
            panelInferior.Controls.AddRange(new Control[]
            {
                Etiqueta("Título:"), txtTitulo, Etiqueta("ISBN:"), txtIsbn,
                Etiqueta("Ejemplares:"), numEjemplares, Etiqueta("Autor:"), cmbAutor,
                Etiqueta("Categoría:"), cmbCategoria, btnAgregar, btnEliminar,
                txtNuevoAutor, txtNacionalidad, btnNuevoAutor, btnEliminarAutor,
                txtNuevaCategoria, btnNuevaCategoria, btnEliminarCategoria
            });

            Controls.Add(grid);
            Controls.Add(panelInferior);
            Controls.Add(panelBusqueda);

            AcceptButton = btnBuscar;

            btnBuscar.Click += (s, e) => Ejecutar(() => MostrarLibros(_libros.Buscar(txtBuscar.Text)));
            btnTodos.Click += (s, e) => Ejecutar(() => { txtBuscar.Clear(); MostrarLibros(_libros.Listar()); });
            btnLectores.Click += (s, e) => { using var ventana = new FormLectores(); ventana.ShowDialog(this); };
            btnPrestamos.Click += (s, e) =>
            {
                using var ventana = new FormPrestamos();
                ventana.ShowDialog(this);
                Ejecutar(() => MostrarLibros(_libros.Listar()));
            };
            btnAgregar.Click += (s, e) => Ejecutar(AgregarLibro);
            btnEliminar.Click += (s, e) => Ejecutar(EliminarLibro);
            btnNuevoAutor.Click += (s, e) => Ejecutar(() =>
            {
                _autores.Registrar(txtNuevoAutor.Text, txtNacionalidad.Text);
                txtNuevoAutor.Clear();
                txtNacionalidad.Clear();
                CargarCombos();
            });
            btnEliminarAutor.Click += (s, e) => Ejecutar(EliminarAutor);
            btnNuevaCategoria.Click += (s, e) => Ejecutar(() =>
            {
                _categorias.Registrar(txtNuevaCategoria.Text);
                txtNuevaCategoria.Clear();
                CargarCombos();
            });
            btnEliminarCategoria.Click += (s, e) => Ejecutar(EliminarCategoria);

            Load += (s, e) => Ejecutar(() => { CargarCombos(); MostrarLibros(_libros.Listar()); });
        }

        private void AgregarLibro()
        {
            if (cmbAutor.SelectedItem is not Autor autor || cmbCategoria.SelectedItem is not Categoria categoria)
                throw new InvalidOperationException("Primero registra un autor y una categoría.");

            _libros.Registrar(txtTitulo.Text, txtIsbn.Text, (int)numEjemplares.Value, autor, categoria);

            txtTitulo.Clear();
            txtIsbn.Clear();
            numEjemplares.Value = 1;
            MostrarLibros(_libros.Listar());
        }

        private void EliminarLibro()
        {
            if (grid.CurrentRow is null) return;

            int id = Convert.ToInt32(grid.CurrentRow.Cells["IdLibro"].Value);
            var respuesta = MessageBox.Show("¿Eliminar el libro seleccionado?", "BiblioTeca",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            _libros.Eliminar(id);
            MostrarLibros(_libros.Listar());
        }

        private void EliminarAutor()
        {
            if (cmbAutor.SelectedItem is not Autor autor) return;

            var respuesta = MessageBox.Show($"¿Eliminar al autor '{autor.Nombre}'?", "BiblioTeca",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            _autores.Eliminar(autor.IdAutor);
            CargarCombos();
        }

        private void EliminarCategoria()
        {
            if (cmbCategoria.SelectedItem is not Categoria categoria) return;

            var respuesta = MessageBox.Show($"¿Eliminar la categoría '{categoria.Nombre}'?", "BiblioTeca",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            _categorias.Eliminar(categoria.IdCategoria);
            CargarCombos();
        }

        private void CargarCombos()
        {
            cmbAutor.DataSource = _autores.Listar();
            cmbAutor.DisplayMember = nameof(Autor.Nombre);
            cmbCategoria.DataSource = _categorias.Listar();
            cmbCategoria.DisplayMember = nameof(Categoria.Nombre);
        }

        private void MostrarLibros(List<Libro> libros)
        {
            grid.DataSource = libros.Select(l => new
            {
                l.IdLibro,
                l.Titulo,
                Autor = l.Autor?.Nombre,
                Categoria = l.Categoria?.Nombre,
                l.ISBN,
                l.Ejemplares,
                l.Disponibles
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