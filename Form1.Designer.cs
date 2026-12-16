using System.Drawing;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelMarca = new Panel();
            lblMarca = new Label();
            lblMarcaDescripcion = new Label();
            lblMarcaPie = new Label();
            panelLogin = new Panel();
            lblTitulo = new Label();
            panelAcento = new Panel();
            lblSubtitulo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblContrasena = new Label();
            txtContrasena = new TextBox();
            btnEntrar = new Button();
            lblPieLogin = new Label();
            panelMarca.SuspendLayout();
            panelLogin.SuspendLayout();
            SuspendLayout();
            // 
            // panelMarca
            // 
            panelMarca.BackColor = Color.FromArgb(44, 62, 80);
            panelMarca.Controls.Add(lblMarca);
            panelMarca.Controls.Add(lblMarcaDescripcion);
            panelMarca.Controls.Add(lblMarcaPie);
            panelMarca.Dock = DockStyle.Left;
            panelMarca.Location = new Point(0, 0);
            panelMarca.Margin = new Padding(4, 4, 4, 4);
            panelMarca.Name = "panelMarca";
            panelMarca.Size = new Size(400, 650);
            panelMarca.TabIndex = 0;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            lblMarca.ForeColor = Color.White;
            lblMarca.Location = new Point(48, 185);
            lblMarca.Margin = new Padding(4, 0, 4, 0);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(214, 106);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "SCIP";
            // 
            // lblMarcaDescripcion
            // 
            lblMarcaDescripcion.Font = new Font("Segoe UI", 11F);
            lblMarcaDescripcion.ForeColor = Color.FromArgb(214, 219, 223);
            lblMarcaDescripcion.Location = new Point(52, 300);
            lblMarcaDescripcion.Margin = new Padding(4, 0, 4, 0);
            lblMarcaDescripcion.Name = "lblMarcaDescripcion";
            lblMarcaDescripcion.Size = new Size(300, 88);
            lblMarcaDescripcion.TabIndex = 1;
            lblMarcaDescripcion.Text = "Sistema de Control de Inventarios y Préstamos";
            // 
            // lblMarcaPie
            // 
            lblMarcaPie.AutoSize = true;
            lblMarcaPie.Font = new Font("Segoe UI", 8.5F);
            lblMarcaPie.ForeColor = Color.FromArgb(174, 182, 191);
            lblMarcaPie.Location = new Point(52, 575);
            lblMarcaPie.Margin = new Padding(4, 0, 4, 0);
            lblMarcaPie.Name = "lblMarcaPie";
            lblMarcaPie.Size = new Size(272, 23);
            lblMarcaPie.TabIndex = 2;
            lblMarcaPie.Text = "Catálogos · Préstamos · Consultas ";
            // 
            // panelLogin
            // 
            panelLogin.BackColor = Color.White;
            panelLogin.Controls.Add(lblTitulo);
            panelLogin.Controls.Add(panelAcento);
            panelLogin.Controls.Add(lblSubtitulo);
            panelLogin.Controls.Add(lblUsuario);
            panelLogin.Controls.Add(txtUsuario);
            panelLogin.Controls.Add(lblContrasena);
            panelLogin.Controls.Add(txtContrasena);
            panelLogin.Controls.Add(btnEntrar);
            panelLogin.Controls.Add(lblPieLogin);
            panelLogin.Dock = DockStyle.Fill;
            panelLogin.Location = new Point(400, 0);
            panelLogin.Margin = new Padding(4, 4, 4, 4);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(675, 650);
            panelLogin.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitulo.Location = new Point(125, 112);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(296, 60);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Iniciar sesión";
            // 
            // panelAcento
            // 
            panelAcento.BackColor = Color.FromArgb(44, 62, 80);
            panelAcento.Location = new Point(125, 185);
            panelAcento.Margin = new Padding(4, 4, 4, 4);
            panelAcento.Name = "panelAcento";
            panelAcento.Size = new Size(60, 4);
            panelAcento.TabIndex = 1;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(110, 118, 126);
            lblSubtitulo.Location = new Point(125, 202);
            lblSubtitulo.Margin = new Padding(4, 0, 4, 0);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(463, 25);
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "Escribe el rol como usuario y la contraseña de prueba";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.FromArgb(52, 73, 94);
            lblUsuario.Location = new Point(125, 269);
            lblUsuario.Margin = new Padding(4, 0, 4, 0);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(119, 25);
            lblUsuario.TabIndex = 3;
            lblUsuario.Text = "Usuario (rol)";
            // 
            // txtUsuario
            // 
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Font = new Font("Segoe UI", 11F);
            txtUsuario.Location = new Point(125, 298);
            txtUsuario.Margin = new Padding(4, 4, 4, 4);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(424, 37);
            txtUsuario.TabIndex = 0;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblContrasena.ForeColor = Color.FromArgb(52, 73, 94);
            lblContrasena.Location = new Point(125, 365);
            lblContrasena.Margin = new Padding(4, 0, 4, 0);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(108, 25);
            lblContrasena.TabIndex = 4;
            lblContrasena.Text = "Contraseña";
            // 
            // txtContrasena
            // 
            txtContrasena.BorderStyle = BorderStyle.FixedSingle;
            txtContrasena.Font = new Font("Segoe UI", 11F);
            txtContrasena.Location = new Point(125, 394);
            txtContrasena.Margin = new Padding(4, 4, 4, 4);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(424, 37);
            txtContrasena.TabIndex = 1;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.FromArgb(44, 62, 80);
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.Location = new Point(125, 475);
            btnEntrar.Margin = new Padding(4, 4, 4, 4);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(425, 52);
            btnEntrar.TabIndex = 2;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            // 
            // lblPieLogin
            // 
            lblPieLogin.AutoSize = true;
            lblPieLogin.Font = new Font("Segoe UI", 8.5F);
            lblPieLogin.ForeColor = Color.FromArgb(149, 157, 165);
            lblPieLogin.Location = new Point(125, 560);
            lblPieLogin.Margin = new Padding(4, 0, 4, 0);
            lblPieLogin.Name = "lblPieLogin";
            lblPieLogin.Size = new Size(224, 23);
            lblPieLogin.TabIndex = 5;
            lblPieLogin.Text = "SCIP · Control de préstamos";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1075, 650);
            Controls.Add(panelLogin);
            Controls.Add(panelMarca);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SCIP - Iniciar sesión";
            panelMarca.ResumeLayout(false);
            panelMarca.PerformLayout();
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMarca;
        private Label lblMarca;
        private Label lblMarcaDescripcion;
        private Label lblMarcaPie;
        private Panel panelLogin;
        private Label lblTitulo;
        private Panel panelAcento;
        private Label lblSubtitulo;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private TextBox txtContrasena;
        private Button btnEntrar;
        private Label lblPieLogin;
    }
}
