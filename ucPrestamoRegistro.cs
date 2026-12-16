using System.Data;

namespace Gestordeprestamo
{
    public partial class ucPrestamoRegistro : UserControl
    {
        private readonly Dictionary<string, string> _alumnosPorMatricula = new(StringComparer.OrdinalIgnoreCase);
        private bool _registroRealizado;

        public ucPrestamoRegistro()
        {
            InitializeComponent();
            try
            {
                dtpFechaPrestamo.Value = DateTime.Today;
                dtpFechaDevolucion.Value = DateTime.Today.AddDays(3);
                txtMatricula.TextChanged += txtMatricula_TextChanged;
                cmbMaterial.SelectedIndexChanged += cmbMaterial_SelectedIndexChanged;
                btnAgregar.Click += btnAgregar_Click;
                btnRegistrar.Click += btnRegistrar_Click;
                btnLimpiar.Click += btnLimpiar_Click;
                dgvEjemplares.CellContentClick += dgvEjemplares_CellContentClick;
                CargarAlumnos();
                CargarMateriales();
                PrepararNuevoPrestamo();
            }
            catch (Exception ex) { MostrarError("No se pudo inicializar el formulario de préstamos", ex); }
        }

        private void CargarAlumnos()
        {
            try
            {
                var t = MySQLConnection.Consultar("SELECT Matricula,Nombre FROM alumno WHERE estado='Activo' ORDER BY Matricula");
                _alumnosPorMatricula.Clear();
                var sugerencias = new AutoCompleteStringCollection();
                foreach (DataRow row in t.Rows)
                {
                    string matricula = Convert.ToString(row["Matricula"]) ?? "";
                    string nombre = Convert.ToString(row["Nombre"]) ?? "";
                    if (string.IsNullOrWhiteSpace(matricula)) continue;
                    _alumnosPorMatricula[matricula] = nombre;
                    sugerencias.Add(matricula);
                }
                txtMatricula.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtMatricula.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtMatricula.AutoCompleteCustomSource = sugerencias;
            }
            catch (Exception ex) { MostrarError("No se pudieron cargar los alumnos", ex); }
        }

        private void txtMatricula_TextChanged(object? sender, EventArgs e)
        {
            if (_registroRealizado) return;
            string matricula = txtMatricula.Text.Trim();
            txtAlumno.Text = _alumnosPorMatricula.TryGetValue(matricula, out string? nombre) ? nombre : "";
        }

        private void CargarMateriales()
        {
            try
            {
                cmbMaterial.Items.Clear();
                foreach (var material in PrestamoRepository.Materiales()) cmbMaterial.Items.Add(material);
                cmbMaterial.SelectedIndex = -1; cmbEjemplar.Items.Clear();
            }
            catch (Exception ex) { MostrarError("No se pudieron cargar los materiales", ex); }
        }
        private void CargarEjemplares()
        {
            try
            {
                cmbEjemplar.Items.Clear();
                if (cmbMaterial.SelectedItem is not MaterialPrestamo material) return;
                var usados = ObtenerEjemplaresAgregados().Select(x => x.IdEjemplar).ToList();
                foreach (var ejemplar in PrestamoRepository.EjemplaresDisponibles(material.IdMaterial))
                    if (!usados.Contains(ejemplar.IdEjemplar)) cmbEjemplar.Items.Add(ejemplar);
                if (cmbEjemplar.Items.Count > 0) cmbEjemplar.SelectedIndex = 0;
            }
            catch (Exception ex) { MostrarError("No se pudieron cargar los ejemplares", ex); }
        }

        private void cmbMaterial_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CargarEjemplares();
        }

        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbMaterial.SelectedItem is not MaterialPrestamo material)
                { MessageBox.Show(this, "Seleccione un material.", "Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (cmbEjemplar.SelectedItem is not EjemplarPrestamo ejemplar)
                { MessageBox.Show(this, "No hay ejemplares disponibles.", "Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                foreach (DataGridViewRow row in dgvEjemplares.Rows)
                    if (Convert.ToInt32(row.Cells[colEjemplar.Index].Tag) == ejemplar.IdEjemplar) { MessageBox.Show(this, "El ejemplar ya fue agregado.", "Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                int idx = dgvEjemplares.Rows.Add(ejemplar.IdEjemplar, ejemplar.NumEjemplar, material.Clave, material.Descripcion, material.Laboratorio, "Quitar");
                dgvEjemplares.Rows[idx].Cells[colEjemplar.Index].Value = ejemplar.NumEjemplar;
                dgvEjemplares.Rows[idx].Cells[colEjemplar.Index].Tag = ejemplar.IdEjemplar;
                CargarEjemplares();
            }
            catch (Exception ex) { MostrarError("No se pudo agregar el ejemplar", ex); }
        }

        private void dgvEjemplares_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == colQuitar.Index)
                {
                    dgvEjemplares.Rows.RemoveAt(e.RowIndex);
                    CargarEjemplares();
                }
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo quitar el ejemplar", ex);
            }
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMatricula.Text) || string.IsNullOrWhiteSpace(txtAlumno.Text))
                { MessageBox.Show(this, "Capture matrícula y nombre del alumno.", "Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (dgvEjemplares.Rows.Count == 0) { MessageBox.Show(this, "Agregue al menos un ejemplar.", "Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (dtpFechaDevolucion.Value.Date < dtpFechaPrestamo.Value.Date) { MessageBox.Show(this, "Fecha de devolución inválida.", "Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                int idLab = MySQLConnection.Consultar("SELECT idLaboratorista FROM laboratorista WHERE estado='Activo' LIMIT 1").Rows.Count > 0
                    ? Convert.ToInt32(MySQLConnection.Consultar("SELECT idLaboratorista FROM laboratorista WHERE estado='Activo' LIMIT 1").Rows[0][0]) : 0;
                if (idLab == 0) { MessageBox.Show(this, "No hay laboratorista activo registrado.", "Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                var prestamo = new Prestamo
                {
                    Matricula = txtMatricula.Text.Trim(), NombreAlumno = txtAlumno.Text.Trim(),
                    FechaPrestamo = dtpFechaPrestamo.Value.Date, FechaDevolucion = dtpFechaDevolucion.Value.Date,
                    Observaciones = txtObservaciones.Text.Trim(), Ejemplares = ObtenerEjemplaresAgregados()
                };
                PrestamoRepository.RegistrarPrestamo(prestamo, idLab);
                txtFolio.Text = prestamo.Folio;
                _registroRealizado = true;
                btnRegistrar.Enabled = false;
                MessageBox.Show(this, $"Préstamo registrado con folio {prestamo.Folio}.", "Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MostrarError("No se pudo registrar el préstamo", ex); }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            PrepararNuevoPrestamo();
        }

        private void PrepararNuevoPrestamo()
        {
            try
            {
                _registroRealizado = false;
                btnRegistrar.Enabled = true;
                txtFolio.Text = "(Nuevo)";
                txtMatricula.Clear(); txtAlumno.Clear(); txtObservaciones.Clear();
                dtpFechaPrestamo.Value = DateTime.Today; dtpFechaDevolucion.Value = DateTime.Today.AddDays(3);
                dgvEjemplares.Rows.Clear(); cmbMaterial.SelectedIndex = -1; cmbEjemplar.Items.Clear(); txtMatricula.Focus();
            }
            catch (Exception ex) { MostrarError("No se pudo limpiar el formulario de préstamos", ex); }
        }
        private List<EjemplarEnPrestamo> ObtenerEjemplaresAgregados()
        {
            var lista = new List<EjemplarEnPrestamo>();
            foreach (DataGridViewRow row in dgvEjemplares.Rows)
            {
                lista.Add(new EjemplarEnPrestamo
                {
                    IdEjemplar = Convert.ToInt32(row.Cells[colEjemplar.Index].Tag),
                    NumEjemplar = Convert.ToString(row.Cells[colEjemplar.Index].Value) ?? "",
                    Clave = Convert.ToString(row.Cells[colClave.Index].Value) ?? "",
                    MaterialDescripcion = Convert.ToString(row.Cells[colMaterial.Index].Value) ?? "",
                    Laboratorio = Convert.ToString(row.Cells[colLaboratorio.Index].Value) ?? "",
                    CostoDevolucion = 0m
                });
            }
            return lista;
        }

        private void MostrarError(string mensaje, Exception ex)
        {
            MessageBox.Show(this, mensaje + "\n" + ex.Message, "Préstamos",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
