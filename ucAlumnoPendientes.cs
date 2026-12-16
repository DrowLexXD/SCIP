using System;
using System.Linq;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    public partial class ucAlumnoPendientes : UserControl
    {
        private readonly string _matricula;

        public ucAlumnoPendientes()
            : this(SesionActual.Matricula)
        {
        }

        public ucAlumnoPendientes(string matricula)
        {
            InitializeComponent();

            _matricula = matricula?.Trim() ?? string.Empty;

            try
            {
                txtMatricula.Text = _matricula;
                btnConsultar.Click += btnConsultar_Click;

                CargarPendientes(false);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo inicializar la consulta de pendientes", ex);
            }
        }

        public void Refrescar()
        {
            CargarPendientes(false);
        }

        private void btnConsultar_Click(object? sender, EventArgs e)
        {
            CargarPendientes(true);
        }

        private void CargarPendientes(bool mostrarAviso)
        {
            try
            {
                dgvPendientes.Rows.Clear();

                if (string.IsNullOrWhiteSpace(_matricula))
                {
                    lblMensaje.Text = "No se encontró una matrícula asociada a la sesión.";
                    if (mostrarAviso)
                    {
                        MessageBox.Show(this, lblMensaje.Text, "Mis pendientes",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    return;
                }

                var prestamos = PrestamoRepository.PrestamosDeAlumno(_matricula)
                    .Where(p => !string.Equals(p.Estatus, "DEVUELTO", StringComparison.OrdinalIgnoreCase));

                int pendientes = 0;

                foreach (var prestamo in prestamos)
                {
                    foreach (var ejemplar in prestamo.Ejemplares)
                    {
                        if (prestamo.EjemplaresDevueltos.Contains(ejemplar.IdEjemplar))
                        {
                            continue;
                        }

                        bool adeudoVigente = string.Equals(prestamo.Estatus, "PENDIENTE_ENTREGA",
                            StringComparison.OrdinalIgnoreCase);

                        dgvPendientes.Rows.Add(
                            prestamo.IdPrestamo,
                            ejemplar.NumEjemplar,
                            ejemplar.Clave,
                            ejemplar.MaterialDescripcion,
                            ejemplar.Laboratorio,
                            prestamo.FechaDevolucion.ToString("dd/MM/yyyy"),
                            prestamo.Estatus,
                            adeudoVigente ? ejemplar.CostoDevolucion.ToString("C2") : "—");

                        pendientes++;
                    }
                }

                if (pendientes == 0)
                {
                    lblMensaje.Text = "No tienes materiales pendientes por entregar.";
                    if (mostrarAviso)
                    {
                        MessageBox.Show(this, lblMensaje.Text, "Mis pendientes",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    lblMensaje.Text = $"Tienes {pendientes} material(es) pendiente(s) por entregar.";
                }
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron consultar los materiales pendientes", ex);
            }
        }

        private void MostrarError(string mensaje, Exception ex)
        {
            MessageBox.Show(this, mensaje + "\n" + ex.Message, "Mis pendientes",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
