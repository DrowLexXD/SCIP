using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    public partial class ucDevoluciones : UserControl
    {
        private Prestamo? _prestamoActual;
        private bool _actualizando;

        public ucDevoluciones()
        {
            InitializeComponent();

            try
            {
                btnBuscar.Click += btnBuscar_Click;
                btnRegistrar.Click += btnRegistrar_Click;
                btnLimpiar.Click += btnLimpiar_Click;
                chkDano.CheckedChanged += Detalle_CheckedChanged;
                chkExtravio.CheckedChanged += Detalle_CheckedChanged;
                chkAdeudoCubierto.CheckedChanged += Detalle_CheckedChanged;
                dgvEjemplares.CurrentCellDirtyStateChanged += dgvEjemplares_CurrentCellDirtyStateChanged;
                dgvEjemplares.CellValueChanged += dgvEjemplares_CellValueChanged;
                txtFolio.KeyDown += txtFolio_KeyDown;

                txtFolio.Clear();
                btnRegistrar.Enabled = false;
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo inicializar la interfaz de devoluciones", ex);
            }
        }

        public void Refrescar()
        {
            if (_prestamoActual != null)
            {
                BuscarPrestamo();
            }
        }

        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            BuscarPrestamo();
        }

        private void txtFolio_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BuscarPrestamo();
            }
        }

        private void BuscarPrestamo()
        {
            try
            {
                string folio = txtFolio.Text.Trim();

                if (string.IsNullOrWhiteSpace(folio))
                {
                    MessageBox.Show(this, "Ingrese el folio del préstamo a consultar.", "Devoluciones",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtFolio.Focus();
                    return;
                }

                if (!int.TryParse(folio, out int idPrestamo))
                {
                    MessageBox.Show(this, "El folio debe ser numérico.", "Devoluciones", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var prestamo = PrestamoRepository.BuscarPrestamo(idPrestamo);
                if (prestamo == null)
                {
                    LimpiarCampos();
                    txtFolio.Text = folio;
                    MessageBox.Show(this, $"No se encontró un préstamo con el folio {folio}.", "Devoluciones",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MostrarPrestamo(prestamo);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo consultar el préstamo", ex);
            }
        }

        private void MostrarPrestamo(Prestamo prestamo)
        {
            _actualizando = true;

            try
            {
                _prestamoActual = prestamo;

                txtFolio.Text = prestamo.Folio;
                txtNombre.Text = prestamo.NombreAlumno;
                txtEstatus.Text = prestamo.Estatus;
                txtFechaPrestamo.Text = prestamo.FechaPrestamo.ToString("dd/MM/yyyy");
                txtFechaLimite.Text = prestamo.FechaDevolucion.ToString("dd/MM/yyyy");
                txtObservaciones.Text = prestamo.Observaciones;

                dgvEjemplares.Rows.Clear();
                foreach (var ejemplar in prestamo.Ejemplares)
                {
                    bool entregado = prestamo.EjemplaresDevueltos.Contains(ejemplar.IdEjemplar);
                    int indice = dgvEjemplares.Rows.Add(
                        entregado,
                        ejemplar.NumEjemplar,
                        ejemplar.Clave,
                        ejemplar.MaterialDescripcion,
                        ejemplar.CostoDevolucion.ToString("C2"));
                    dgvEjemplares.Rows[indice].Cells[colEjemplar.Index].Tag = ejemplar.IdEjemplar;

                    if (entregado)
                    {
                        dgvEjemplares.Rows[indice].Cells[colEntregar.Index].ReadOnly = true;
                        dgvEjemplares.Rows[indice].Cells[colEntregar.Index].Style.BackColor = Color.Gainsboro;
                    }
                }

                chkDano.Checked = false;
                chkExtravio.Checked = false;
                chkAdeudoCubierto.Checked = false;
                btnRegistrar.Enabled = !string.Equals(prestamo.Estatus, "DEVUELTO", StringComparison.OrdinalIgnoreCase);
            }
            finally
            {
                _actualizando = false;
            }

            ActualizarEstatusPrevisto();
        }

        private void Detalle_CheckedChanged(object? sender, EventArgs e)
        {
            ActualizarEstatusPrevisto();
        }

        private void dgvEjemplares_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dgvEjemplares.IsCurrentCellDirty && dgvEjemplares.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvEjemplares.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvEjemplares_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colEntregar.Index)
            {
                ActualizarEstatusPrevisto();
            }
        }

        private void ActualizarEstatusPrevisto()
        {
            if (_actualizando) return;

            if (_prestamoActual == null)
            {
                txtEstatusEntrega.Text = string.Empty;
                return;
            }

            bool hayEntregados = false;
            bool hayPendientesPorEntregar = false;

            foreach (DataGridViewRow row in dgvEjemplares.Rows)
            {
                bool marcado = Convert.ToBoolean(row.Cells[colEntregar.Index].Value ?? false);
                if (marcado)
                {
                    hayEntregados = true;
                }
                else
                {
                    hayPendientesPorEntregar = true;
                }
            }

            bool costoPendiente = (chkDano.Checked || chkExtravio.Checked) && !chkAdeudoCubierto.Checked;

            if (!hayEntregados && !chkDano.Checked && !chkExtravio.Checked)
            {
                txtEstatusEntrega.Text = _prestamoActual.Estatus;
                return;
            }

            txtEstatusEntrega.Text = (hayPendientesPorEntregar || costoPendiente)
                ? "PENDIENTE_ENTREGA"
                : "DEVUELTO";
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_prestamoActual == null)
                {
                    MessageBox.Show(this, "Primero busque un préstamo por folio.", "Devoluciones",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtFolio.Focus();
                    return;
                }

                if (string.Equals(_prestamoActual.Estatus, "DEVUELTO", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(this, "Este préstamo ya fue devuelto en su totalidad.", "Devoluciones",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var entregados = new List<int>();
                bool hayFaltantes = false;
                foreach (DataGridViewRow row in dgvEjemplares.Rows)
                {
                    int idEj = Convert.ToInt32(row.Cells[colEjemplar.Index].Tag);
                    bool marcado = Convert.ToBoolean(row.Cells[colEntregar.Index].Value ?? false);
                    if (marcado) { if (!entregados.Contains(idEj)) entregados.Add(idEj); }
                    else { hayFaltantes = true; }
                }

                if (entregados.Count == 0 && !chkExtravio.Checked)
                {
                    MessageBox.Show(this,
                        "Marque al menos un ejemplar para entregar o indique que hubo extravío.",
                        "Devoluciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                bool costoPendiente = (chkDano.Checked || chkExtravio.Checked) && !chkAdeudoCubierto.Checked;
                string estatus = (hayFaltantes || costoPendiente) ? "PENDIENTE_ENTREGA" : "DEVUELTO";

                var confirmacion = MessageBox.Show(this,
                    $"Se registrará la devolución del folio {_prestamoActual.Folio}.\n" +
                    $"Estatus resultante: {estatus}\n\n¿Desea continuar?",
                    "Confirmar devolución", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacion != DialogResult.Yes)
                {
                    return;
                }

                PrestamoRepository.RegistrarDevolucion(_prestamoActual.IdPrestamo, entregados, estatus, txtObservaciones.Text.Trim(), chkDano.Checked ? 0m : 0m, chkAdeudoCubierto.Checked, chkExtravio.Checked ? 0m : 0m, chkAdeudoCubierto.Checked);

                string mensaje = $"Devolución registrada. El préstamo {_prestamoActual.Folio} quedó con estatus {estatus}.";
                if (estatus == "PENDIENTE_ENTREGA")
                {
                    mensaje += "\n\nEl préstamo permanecerá pendiente de entrega hasta que se cubra el costo de devolución.";
                }

                MessageBox.Show(this, mensaje, "Devoluciones", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var actualizado = PrestamoRepository.BuscarPrestamo(_prestamoActual.IdPrestamo) ?? _prestamoActual;
                _prestamoActual = actualizado;
                txtEstatus.Text = actualizado.Estatus;
                txtEstatusEntrega.Text = actualizado.Estatus;
                ActualizarEjemplaresDevueltosEnGrid(actualizado);
                btnRegistrar.Enabled = !string.Equals(actualizado.Estatus, "DEVUELTO", StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo registrar la devolución", ex);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
            txtFolio.Focus();
        }

        private void LimpiarCampos()
        {
            _actualizando = true;

            try
            {
                _prestamoActual = null;
                btnRegistrar.Enabled = false;
                txtFolio.Clear();
                txtNombre.Clear();
                txtEstatus.Clear();
                txtFechaPrestamo.Clear();
                txtFechaLimite.Clear();
                txtEstatusEntrega.Clear();
                txtObservaciones.Clear();
                chkDano.Checked = false;
                chkExtravio.Checked = false;
                chkAdeudoCubierto.Checked = false;
                dgvEjemplares.Rows.Clear();
            }
            finally
            {
                _actualizando = false;
            }
        }

        private void ActualizarEjemplaresDevueltosEnGrid(Prestamo prestamo)
        {
            _actualizando = true;

            try
            {
                foreach (DataGridViewRow row in dgvEjemplares.Rows)
                {
                    int idEjemplar = Convert.ToInt32(row.Cells[colEjemplar.Index].Tag);
                    bool devuelto = prestamo.EjemplaresDevueltos.Contains(idEjemplar);
                    var celda = row.Cells[colEntregar.Index];
                    celda.Value = devuelto;
                    celda.ReadOnly = devuelto;
                    celda.Style.BackColor = devuelto ? Color.Gainsboro : SystemColors.Window;
                }
            }
            finally
            {
                _actualizando = false;
            }
        }

        private void MostrarError(string mensaje, Exception ex)
        {
            MessageBox.Show(this, mensaje + "\n" + ex.Message, "Devoluciones",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void grpDatos_Enter(object sender, EventArgs e)
        {

        }
    }
}
