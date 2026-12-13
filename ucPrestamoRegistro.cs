using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    public partial class ucPrestamoRegistro : UserControl
    {
        public ucPrestamoRegistro()
        {
            InitializeComponent();

            try
            {
                dtpFechaPrestamo.Value = DateTime.Today;
                dtpFechaDevolucion.Value = DateTime.Today.AddDays(3);

                cmbMaterial.SelectedIndexChanged += cmbMaterial_SelectedIndexChanged;
                btnAgregar.Click += btnAgregar_Click;
                btnRegistrar.Click += btnRegistrar_Click;
                btnLimpiar.Click += btnLimpiar_Click;
                dgvEjemplares.CellContentClick += dgvEjemplares_CellContentClick;

                CargarMateriales();
                PrepararNuevoPrestamo();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo inicializar el formulario de préstamos", ex);
            }
        }

        private void CargarMateriales()
        {
            try
            {
                cmbMaterial.Items.Clear();
                foreach (var material in PrestamoRepository.Materiales)
                {
                    cmbMaterial.Items.Add(material);
                }

                cmbMaterial.SelectedIndex = -1;
                cmbEjemplar.Items.Clear();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los materiales", ex);
            }
        }

        private void CargarEjemplares()
        {
            try
            {
                cmbEjemplar.Items.Clear();

                if (cmbMaterial.SelectedItem is not MaterialPrestamo material)
                {
                    return;
                }

                var usados = ObtenerEjemplaresAgregados().Select(x => x.EjemplarId).ToList();
                foreach (var ejemplar in PrestamoRepository.EjemplaresDisponibles(material.Clave))
                {
                    if (!usados.Contains(ejemplar.Id))
                    {
                        cmbEjemplar.Items.Add(ejemplar);
                    }
                }

                if (cmbEjemplar.Items.Count > 0)
                {
                    cmbEjemplar.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los ejemplares", ex);
            }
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
                {
                    MessageBox.Show(this, "Seleccione un material para agregar.", "Préstamos",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (cmbEjemplar.SelectedItem is not EjemplarPrestamo ejemplar)
                {
                    MessageBox.Show(this, "No hay ejemplares disponibles para el material seleccionado.", "Préstamos",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                bool yaAgregado = dgvEjemplares.Rows
                    .Cast<DataGridViewRow>()
                    .Any(row => string.Equals(Convert.ToString(row.Cells[colEjemplar.Index].Value), ejemplar.Id,
                        StringComparison.OrdinalIgnoreCase));

                if (yaAgregado)
                {
                    MessageBox.Show(this, "El ejemplar ya fue agregado a este préstamo.", "Préstamos",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dgvEjemplares.Rows.Add(ejemplar.Id, material.Clave, material.Descripcion, material.Laboratorio, "Quitar");
                CargarEjemplares();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo agregar el ejemplar", ex);
            }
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
                if (string.IsNullOrWhiteSpace(txtMatricula.Text))
                {
                    MessageBox.Show(this, "Capture la matrícula del alumno.", "Préstamos",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMatricula.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAlumno.Text))
                {
                    MessageBox.Show(this, "Capture el nombre del alumno.", "Préstamos",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtAlumno.Focus();
                    return;
                }

                if (dgvEjemplares.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Agregue al menos un ejemplar al préstamo.", "Préstamos",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (dtpFechaDevolucion.Value.Date < dtpFechaPrestamo.Value.Date)
                {
                    MessageBox.Show(this, "La fecha de devolución no puede ser anterior a la fecha de préstamo.",
                        "Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dtpFechaDevolucion.Value.Date < DateTime.Today)
                {
                    MessageBox.Show(this, "La fecha de devolución no puede ser anterior a la fecha actual.",
                        "Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var prestamo = new Prestamo
                {
                    Folio = txtFolio.Text.Trim(),
                    Matricula = txtMatricula.Text.Trim(),
                    NombreAlumno = txtAlumno.Text.Trim(),
                    FechaPrestamo = dtpFechaPrestamo.Value.Date,
                    FechaDevolucion = dtpFechaDevolucion.Value.Date,
                    Observaciones = txtObservaciones.Text.Trim(),
                    Estatus = "ACTIVO",
                    Ejemplares = ObtenerEjemplaresAgregados()
                };

                PrestamoRepository.RegistrarPrestamo(prestamo);
                PrestamoRepository.ConsumirFolio();

                MessageBox.Show(this,
                    $"Préstamo {prestamo.Folio} registrado correctamente con {prestamo.Ejemplares.Count} ejemplar(es).",
                    "Préstamos", MessageBoxButtons.OK, MessageBoxIcon.Information);

                PrepararNuevoPrestamo();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo registrar el préstamo", ex);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            PrepararNuevoPrestamo();
        }

        private void PrepararNuevoPrestamo()
        {
            try
            {
                txtFolio.Text = PrestamoRepository.SiguienteFolio();
                txtMatricula.Clear();
                txtAlumno.Clear();
                txtObservaciones.Clear();
                dtpFechaPrestamo.Value = DateTime.Today;
                dtpFechaDevolucion.Value = DateTime.Today.AddDays(3);
                dgvEjemplares.Rows.Clear();
                cmbMaterial.SelectedIndex = -1;
                cmbEjemplar.Items.Clear();
                txtMatricula.Focus();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo limpiar el formulario de préstamos", ex);
            }
        }

        private List<EjemplarEnPrestamo> ObtenerEjemplaresAgregados()
        {
            var lista = new List<EjemplarEnPrestamo>();

            foreach (DataGridViewRow row in dgvEjemplares.Rows)
            {
                string clave = Convert.ToString(row.Cells[colClave.Index].Value) ?? string.Empty;
                var material = PrestamoRepository.BuscarMaterial(clave);

                lista.Add(new EjemplarEnPrestamo
                {
                    EjemplarId = Convert.ToString(row.Cells[colEjemplar.Index].Value) ?? string.Empty,
                    Clave = clave,
                    MaterialDescripcion = material?.Descripcion ?? (Convert.ToString(row.Cells[colMaterial.Index].Value) ?? string.Empty),
                    Laboratorio = material?.Laboratorio ?? (Convert.ToString(row.Cells[colLaboratorio.Index].Value) ?? string.Empty),
                    CostoDevolucion = material?.CostoDevolucion ?? 0m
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
