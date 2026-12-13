using System;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    public partial class Form1 : Form
    {
        private const string ContrasenaDemo = "Contraseña";
        private const string MatriculaDemo = "A01234567";
        private const string LaboratorioDemo = "Electrónica";

        public Form1()
        {
            InitializeComponent();

            btnEntrar.Click += btnEntrar_Click;
            AcceptButton = btnEntrar;

            txtUsuario.PlaceholderText = "Administrador / Laboratorista / Alumno";
            txtContrasena.PlaceholderText = "Contraseña";
        }

        private void btnEntrar_Click(object? sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            string? rol = ObtenerRol(usuario);
            if (rol == null)
            {
                MessageBox.Show(this,
                    "Usuario inválido.\nEscriba exactamente uno de estos roles:\nAdministrador, Laboratorista o Alumno.",
                    "SCIP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUsuario.Focus();
                return;
            }

            if (!EsContrasenaValida(contrasena))
            {
                MessageBox.Show(this, "Contraseña incorrecta. Use: Contraseña", "SCIP",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtContrasena.Focus();
                return;
            }

            try
            {
                SesionActual.Nombre = rol;
                SesionActual.Rol = rol;
                SesionActual.Laboratorio = rol == "Laboratorista" ? LaboratorioDemo : string.Empty;
                SesionActual.Matricula = rol == "Alumno" ? MatriculaDemo : string.Empty;

                Hide();

                using (var menu = new Menu())
                {
                    menu.ShowDialog();
                }

                Close();
            }
            catch (Exception ex)
            {
                Show();
                MessageBox.Show(this, "No se pudo iniciar el sistema.\n" + ex.Message, "SCIP",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string? ObtenerRol(string usuario)
        {
            if (string.Equals(usuario, "Administrador", StringComparison.OrdinalIgnoreCase))
            {
                return "Administrador";
            }

            if (string.Equals(usuario, "Laboratorista", StringComparison.OrdinalIgnoreCase))
            {
                return "Laboratorista";
            }

            if (string.Equals(usuario, "Alumno", StringComparison.OrdinalIgnoreCase))
            {
                return "Alumno";
            }

            return null;
        }

        private static bool EsContrasenaValida(string contrasena)
        {
            return string.Equals(contrasena, ContrasenaDemo, StringComparison.OrdinalIgnoreCase)
                || string.Equals(contrasena, "Contrasena", StringComparison.OrdinalIgnoreCase);
        }
    }
}
