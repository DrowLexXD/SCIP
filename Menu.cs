using System;
using System.Linq;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    public partial class Menu : Form
    {
        private UserControl? _vistaActual;
        private readonly string _nombreUsuario;
        private readonly string _rol;
        private readonly string _laboratorioAsignado;
        private readonly string _matricula;

        public Menu()
            : this(SesionActual.Nombre, SesionActual.Rol, SesionActual.Laboratorio, SesionActual.Matricula)
        {
        }

        public Menu(string nombreUsuario, string rol, string laboratorio, string matricula = "")
        {
            InitializeComponent();

            _nombreUsuario = string.IsNullOrWhiteSpace(nombreUsuario) ? "Usuario" : nombreUsuario.Trim();
            _rol = string.IsNullOrWhiteSpace(rol) ? "Administrador" : rol.Trim();
            _laboratorioAsignado = laboratorio?.Trim() ?? string.Empty;
            _matricula = matricula?.Trim() ?? string.Empty;

            btnDashboard.Click += btnDashboard_Click;
            btnPrestamos.Click += btnPrestamos_Click;
            btnDevoluciones.Click += btnDevoluciones_Click;
            btnMateriales.Click += (_, _) => CargarVista(new FormEmbedder(new Form2()));
            btnLabs.Click += (_, _) => CargarVista(new FormEmbedder(new CatLaboratorio()));
            btnLaborator.Click += (_, _) => CargarVista(new FormEmbedder(new CatLaboratorista()));
            btnAlumnos.Click += (_, _) => CargarVista(new FormEmbedder(new CatAlumnos()));

            ActualizarEncabezado();
            ConfigurarPermisos();

            if (EsAlumno)
            {
                CargarVista(new AlumnoMaterialesForm(_matricula));
            }
            else
            {
                CargarVista(new ucDashboard(EsAdministrador ? string.Empty : _laboratorioAsignado));
            }
        }

        private bool EsAdministrador => string.Equals(_rol, "Administrador", StringComparison.OrdinalIgnoreCase);
        private bool EsAlumno => string.Equals(_rol, "Alumno", StringComparison.OrdinalIgnoreCase);

        private void ActualizarEncabezado()
        {
            string texto = $"{_nombreUsuario}  ·  {_rol}";
            if (EsAlumno && !string.IsNullOrWhiteSpace(_matricula)) texto += $"  ·  {_matricula}";
            else if (!EsAdministrador && !string.IsNullOrWhiteSpace(_laboratorioAsignado)) texto += $"  ·  {_laboratorioAsignado}";
            lblUsuario.Text = texto;
        }

        private void ConfigurarPermisos()
        {
            btnCerrar.Click += (_, _) => { SesionActual.CerrandoSesion = true; DialogResult = DialogResult.OK; Close(); };
            if (EsAdministrador)
            {
                btnPrestamos.Visible = false;
                btnDevoluciones.Visible = false;
                return;
            }
            if (EsAlumno) { panelLateral.Visible = false; return; }
            btnLabs.Visible = false;
            btnLaborator.Visible = false;
            btnAlumnos.Visible = false;
            btnMateriales.Visible = true;
            btnDashboard.Visible = true;
            btnPrestamos.Visible = true;
            btnDevoluciones.Visible = true;
        }

        private void Abrir(Form form)
        {
            try { form.ShowDialog(this); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "SCIP", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { form.Dispose(); }
        }

        private void btnDashboard_Click(object? sender, EventArgs e) => CargarVista(new ucDashboard(EsAdministrador ? string.Empty : _laboratorioAsignado));
        private void btnPrestamos_Click(object? sender, EventArgs e) => CargarVista(new ucPrestamoRegistro());
        private void btnDevoluciones_Click(object? sender, EventArgs e) => CargarVista(new ucDevoluciones());

        private void CargarVista(UserControl vista)
        {
            try
            {
                if (_vistaActual != null) { pnlcontenedor.Controls.Remove(_vistaActual); _vistaActual.Dispose(); _vistaActual = null; }
                foreach (Control control in pnlcontenedor.Controls.Cast<Control>().ToList()) { pnlcontenedor.Controls.Remove(control); control.Dispose(); }
                _vistaActual = vista; vista.Dock = DockStyle.Fill; pnlcontenedor.Controls.Add(vista); vista.BringToFront();
            }
            catch (Exception ex) { MessageBox.Show(this, "No se pudo cargar el módulo solicitado.\n" + ex.Message, "SCIP", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }

    internal static class SesionActual
    {
        public static string Nombre { get; set; } = "Administrador General";
        public static string Rol { get; set; } = "Administrador";
        public static string Laboratorio { get; set; } = string.Empty;
        public static string Matricula { get; set; } = string.Empty;
        public static string? MatriculaUsuario { get; set; }
        public static bool CerrandoSesion { get; set; }
        public static void ExigirAdministrador()
        {
            if (!string.Equals(Rol, "Administrador", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Solo el administrador puede modificar el catálogo.");
        }
    }
}
