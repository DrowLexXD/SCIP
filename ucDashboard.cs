using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    public partial class ucDashboard : UserControl
    {
        private sealed class FilaAtraso
        {
            public string Matricula { get; set; } = string.Empty;
            public string Alumno { get; set; } = string.Empty;
            public int Dias { get; set; }
        }

        private sealed class FilaExistencia
        {
            public string Laboratorio { get; set; } = string.Empty;
            public int Disponibles { get; set; }
            public int Prestados { get; set; }
        }

        private readonly string _laboratorioAsignado;

        public ucDashboard()
            : this(string.Empty)
        {
        }

        public ucDashboard(string laboratorioAsignado)
        {
            InitializeComponent();

            _laboratorioAsignado = laboratorioAsignado?.Trim() ?? string.Empty;

            try
            {
                ConfigurarFiltroLaboratorio();

                cmbLaboratorio.SelectedIndexChanged += cmbLaboratorio_SelectedIndexChanged;
                btnActualizar.Click += btnActualizar_Click;

                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo inicializar el dashboard.\n" + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarFiltroLaboratorio()
        {
            cmbLaboratorio.Items.Clear();

            if (!string.IsNullOrWhiteSpace(_laboratorioAsignado))
            {
                cmbLaboratorio.Items.Add(_laboratorioAsignado);
                cmbLaboratorio.SelectedIndex = 0;
                cmbLaboratorio.Enabled = false;
                return;
            }

            cmbLaboratorio.Items.AddRange(new object[] { "Todos", "Electrónica", "Mecánica", "Cómputo", "Química" });
            cmbLaboratorio.SelectedIndex = 0;
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            CargarDatos();
        }

        private void cmbLaboratorio_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                string laboratorio = cmbLaboratorio.SelectedItem?.ToString() ?? "Todos";

                var atrasos = new List<FilaAtraso>
                {
                    new FilaAtraso { Matricula = "A01234567", Alumno = "Patricio López", Dias = 5 },
                    new FilaAtraso { Matricula = "A01987654", Alumno = "María Fernanda Ruiz", Dias = 7 },
                    new FilaAtraso { Matricula = "A01456789", Alumno = "Luis Ángel Torres", Dias = 4 }
                };

                var existencias = new List<FilaExistencia>
                {
                    new FilaExistencia { Laboratorio = "Electrónica", Disponibles = 12, Prestados = 7 },
                    new FilaExistencia { Laboratorio = "Mecánica", Disponibles = 8, Prestados = 4 },
                    new FilaExistencia { Laboratorio = "Cómputo", Disponibles = 15, Prestados = 5 },
                    new FilaExistencia { Laboratorio = "Química", Disponibles = 4, Prestados = 2 }
                };

                if (!string.Equals(laboratorio, "Todos", StringComparison.OrdinalIgnoreCase))
                {
                    existencias = existencias
                        .Where(x => string.Equals(x.Laboratorio, laboratorio, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                dgvAtrasos.Rows.Clear();
                foreach (var atraso in atrasos)
                {
                    dgvAtrasos.Rows.Add(atraso.Matricula, atraso.Alumno, atraso.Dias);
                }

                dgvExistencias.Rows.Clear();
                foreach (var existencia in existencias)
                {
                    dgvExistencias.Rows.Add(existencia.Laboratorio, existencia.Disponibles, existencia.Prestados);
                }

                lblValorActivos.Text = "12";
                lblValorAtrasos.Text = atrasos.Count.ToString();
                lblValorBajas.Text = "5";
                lblValorPrestados.Text = existencias.Sum(x => x.Prestados).ToString();
                lblActualizado.Text = "Actualizado: " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudieron cargar los indicadores del dashboard.\n" + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
