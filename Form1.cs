using System.Data;

namespace Gestordeprestamo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnEntrar.Click += btnEntrar_Click;
            AcceptButton = btnEntrar;
            txtUsuario.PlaceholderText = "Usuario (ej. admin / LAB-001 / A01234567)";
            txtContrasena.PlaceholderText = "Contraseña";
        }

        private void btnEntrar_Click(object? sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show(this, "Ingrese usuario y contraseña.", "SCIP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                var t = MySQLConnection.Consultar(
                    "SELECT idUsuario, Nombre, `Contraseña`, Rol FROM usuario WHERE Nombre=@p0 AND estado='Activo' LIMIT 1", usuario);
                if (t.Rows.Count == 0 || !string.Equals(Convert.ToString(t.Rows[0]["Contraseña"]), contrasena, StringComparison.Ordinal))
                {
                    MessageBox.Show(this, "Usuario o contraseña incorrectos.", "SCIP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                SesionActual.Nombre = Convert.ToString(t.Rows[0]["Nombre"]) ?? usuario;
                SesionActual.Rol = Convert.ToString(t.Rows[0]["Rol"]) ?? "";
                SesionActual.Laboratorio = string.Empty;
                SesionActual.Matricula = string.Empty;
                int idUsuario = Convert.ToInt32(t.Rows[0]["idUsuario"]);
                if (SesionActual.Rol.Equals("Alumno", StringComparison.OrdinalIgnoreCase))
                {
                    var a = MySQLConnection.Consultar("SELECT Matricula,Nombre FROM alumno WHERE idUsuario=@p0 AND estado='Activo' LIMIT 1", idUsuario);
                    if (a.Rows.Count == 0) { MessageBox.Show(this, "No hay perfil de alumno asociado.", "SCIP", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    SesionActual.Matricula = Convert.ToString(a.Rows[0]["Matricula"]) ?? "";
                    SesionActual.Nombre = Convert.ToString(a.Rows[0]["Nombre"]) ?? SesionActual.Nombre;
                }
                else if (SesionActual.Rol.Equals("Laboratorista", StringComparison.OrdinalIgnoreCase))
                {
                    var l = MySQLConnection.Consultar(
                        "SELECT lab.Nombre FROM laboratorista lb JOIN laboratorios lab ON lab.IdLaboratorio=lb.idLaboratorio WHERE lb.idUsuario=@p0 AND lb.estado='Activo' LIMIT 1", idUsuario);
                    if (l.Rows.Count == 0) { MessageBox.Show(this, "No hay laboratorio asignado al laboratorista.", "SCIP", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    SesionActual.Laboratorio = Convert.ToString(l.Rows[0]["Nombre"]) ?? "";
                }
                Hide();
                using (var menu = new Menu()) { menu.ShowDialog(); }
                if (SesionActual.CerrandoSesion)
                {
                    SesionActual.CerrandoSesion = false;
                    SesionActual.Nombre = string.Empty;
                    SesionActual.Rol = string.Empty;
                    SesionActual.Laboratorio = string.Empty;
                    SesionActual.Matricula = string.Empty;
                    SesionActual.MatriculaUsuario = null;
                    txtUsuario.Clear(); txtContrasena.Clear();
                    Show(); txtUsuario.Focus();
                    return;
                }
                Close();
            }
            catch (Exception ex)
            {
                Show();
                var msg = ex.InnerException?.ToString() ?? ex.ToString();
                try { System.IO.File.AppendAllText(System.IO.Path.Combine(AppContext.BaseDirectory, "login_error.txt"), DateTime.Now + "\n" + msg + "\n---\n"); } catch { }
                MessageBox.Show(this, "No se pudo iniciar el sistema.\n" + msg, "SCIP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
