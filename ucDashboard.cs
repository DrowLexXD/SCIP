using System;
using System.Collections.Generic;
using System.Data;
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
                CargarLaboratorios();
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

        private void CargarLaboratorios()
        {
            string? anterior = cmbLaboratorio.SelectedItem?.ToString();
            cmbLaboratorio.Items.Clear();

            if (!string.IsNullOrWhiteSpace(_laboratorioAsignado))
            {
                cmbLaboratorio.Items.Add(_laboratorioAsignado);
                cmbLaboratorio.SelectedIndex = 0;
                cmbLaboratorio.Enabled = false;
                return;
            }

            cmbLaboratorio.Items.Add("Todos");
            DataTable labs = MySQLConnection.Consultar(
                "SELECT Nombre FROM laboratorios WHERE estado='Activo' ORDER BY Nombre");
            foreach (DataRow row in labs.Rows)
                cmbLaboratorio.Items.Add(Convert.ToString(row["Nombre"]) ?? "");

            int indice = anterior == null ? 0 : cmbLaboratorio.Items.IndexOf(anterior);
            cmbLaboratorio.SelectedIndex = indice >= 0 ? indice : 0;
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            try { CargarLaboratorios(); CargarDatos(); }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void cmbLaboratorio_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try { CargarDatos(); }
            catch (Exception ex) { MostrarError(ex); }
        }

        private string LaboratorioSeleccionado =>
            cmbLaboratorio.SelectedItem?.ToString() ?? "Todos";

        private string FiltroLaboratorio(List<object?> args, string alias)
        {
            string lab = LaboratorioSeleccionado;
            if (string.IsNullOrWhiteSpace(lab) || lab.Equals("Todos", StringComparison.OrdinalIgnoreCase)) return "";
            args.Add(lab);
            return $" AND {alias}.Nombre=@p{args.Count - 1}";
        }

        private string FiltroBajasLaboratorio(List<object?> args)
        {
            string lab = LaboratorioSeleccionado;
            if (string.IsNullOrWhiteSpace(lab) || lab.Equals("Todos", StringComparison.OrdinalIgnoreCase)) return "";
            args.Add(lab);
            return " AND EXISTS (SELECT 1 FROM ejemplares e JOIN laboratorios lab ON lab.IdLaboratorio=e.idLaboratorio WHERE e.idMateriales=m.idMateriales AND lab.Nombre=@p0)";
        }

        private static int LeerEntero(string sql, params object?[] valores)
        {
            DataTable t = MySQLConnection.Consultar(sql, valores);
            return t.Rows.Count == 0 ? 0 : Convert.ToInt32(t.Rows[0][0]);
        }

        private void CargarDatos()
        {
            try
            {
                var argsActivos = new List<object?>();
                string filtroActivos = FiltroLaboratorio(argsActivos, "l");
                int activos = LeerEntero(
                    "SELECT COUNT(*) FROM prestamos p JOIN laboratorios l ON l.IdLaboratorio=p.idLaboratorio WHERE p.Status='ACTIVO'" + filtroActivos,
                    argsActivos.ToArray());

                var argsAtrasos = new List<object?>();
                string filtroAtrasos = FiltroLaboratorio(argsAtrasos, "l");
                DataTable tablaAtrasos = MySQLConnection.Consultar(
                    @"SELECT a.Matricula, a.Nombre, MAX(DATEDIFF(CURDATE(), p.fechaDevolucion)) AS Dias
                      FROM prestamos p
                      JOIN alumno a ON a.idAlumno=p.idAlumno
                      JOIN laboratorios l ON l.IdLaboratorio=p.idLaboratorio
                      WHERE p.Status<>'DEVUELTO' AND p.fechaDevolucion<CURDATE()
                        AND DATEDIFF(CURDATE(), p.fechaDevolucion)>3" + filtroAtrasos +
                    @" GROUP BY a.idAlumno, a.Matricula, a.Nombre
                      ORDER BY Dias DESC", argsAtrasos.ToArray());

                var atrasos = tablaAtrasos.Rows.Cast<DataRow>().Select(r => new FilaAtraso
                {
                    Matricula = Convert.ToString(r["Matricula"]) ?? "",
                    Alumno = Convert.ToString(r["Nombre"]) ?? "",
                    Dias = Convert.ToInt32(r["Dias"])
                }).ToList();

                var argsBajas = new List<object?>();
                string filtroBajas = FiltroBajasLaboratorio(argsBajas);
                int bajas = LeerEntero(
                    "SELECT COUNT(*) FROM materiales m WHERE m.estado='Inactivo'" + filtroBajas,
                    argsBajas.ToArray());

                var argsExistencias = new List<object?>();
                string filtroExistencias = FiltroLaboratorio(argsExistencias, "l");
                DataTable tablaExistencias = MySQLConnection.Consultar(
                    @"SELECT l.Nombre AS Laboratorio,
                             COALESCE(SUM(CASE WHEN e.Status=1 AND e.Prestado=0 THEN 1 ELSE 0 END),0) AS Disponibles,
                             COALESCE(SUM(CASE WHEN e.Status=1 AND e.Prestado=1 THEN 1 ELSE 0 END),0) AS Prestados
                      FROM laboratorios l
                      LEFT JOIN ejemplares e ON e.idLaboratorio=l.IdLaboratorio
                      WHERE l.estado='Activo'" + filtroExistencias +
                    @" GROUP BY l.IdLaboratorio, l.Nombre
                      ORDER BY l.Nombre", argsExistencias.ToArray());

                var existencias = tablaExistencias.Rows.Cast<DataRow>().Select(r => new FilaExistencia
                {
                    Laboratorio = Convert.ToString(r["Laboratorio"]) ?? "",
                    Disponibles = Convert.ToInt32(r["Disponibles"]),
                    Prestados = Convert.ToInt32(r["Prestados"])
                }).ToList();

                dgvAtrasos.Rows.Clear();
                foreach (var atraso in atrasos)
                    dgvAtrasos.Rows.Add(atraso.Matricula, atraso.Alumno, atraso.Dias);

                dgvExistencias.Rows.Clear();
                foreach (var existencia in existencias)
                    dgvExistencias.Rows.Add(existencia.Laboratorio, existencia.Disponibles, existencia.Prestados);

                lblValorActivos.Text = activos.ToString();
                lblValorAtrasos.Text = atrasos.Count.ToString();
                lblValorBajas.Text = bajas.ToString();
                lblValorPrestados.Text = existencias.Sum(x => x.Prestados).ToString();
                lblActualizado.Text = "Actualizado: " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private void MostrarError(Exception ex) =>
            MessageBox.Show(this, "No se pudieron cargar los indicadores del dashboard.\n" + ex.Message,
                "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
