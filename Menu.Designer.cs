namespace Gestordeprestamo
{
    partial class Menu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblLogo = new Label();
            lblUsuario = new Label();
            btnCerrar = new Button();
            panelLateral = new Panel();
            lblMenu = new Label();
            btnDashboard = new Button();
            btnPrestamos = new Button();
            btnDevoluciones = new Button();
            btnMateriales = new Button();
            btnLabs = new Button();
            btnLaborator = new Button();
            btnAlumnos = new Button();
            btnPendientes = new Button();
            pnlcontenedor = new Panel();
            panelTop.SuspendLayout();
            panelLateral.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(44, 62, 80);
            panelTop.BorderStyle = BorderStyle.FixedSingle;
            panelTop.Controls.Add(lblLogo);
            panelTop.Controls.Add(lblUsuario);
            panelTop.Controls.Add(btnCerrar);
            panelTop.Dock = DockStyle.Top;
            panelTop.ForeColor = SystemColors.ButtonFace;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(4);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1375, 74);
            panelTop.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.Location = new Point(19, 16);
            lblLogo.Margin = new Padding(4, 0, 4, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(76, 38);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "SCIP";
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.Location = new Point(851, 20);
            lblUsuario.Margin = new Padding(4, 0, 4, 0);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(375, 35);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario";
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrar.Location = new Point(1239, 18);
            btnCerrar.Margin = new Padding(4);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(119, 40);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar Sesión";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // panelLateral
            // 
            panelLateral.BackColor = Color.WhiteSmoke;
            panelLateral.BorderStyle = BorderStyle.FixedSingle;
            panelLateral.Controls.Add(lblMenu);
            panelLateral.Controls.Add(btnDashboard);
            panelLateral.Controls.Add(btnPrestamos);
            panelLateral.Controls.Add(btnDevoluciones);
            panelLateral.Controls.Add(btnMateriales);
            panelLateral.Controls.Add(btnLabs);
            panelLateral.Controls.Add(btnLaborator);
            panelLateral.Controls.Add(btnAlumnos);
            panelLateral.Controls.Add(btnPendientes);
            panelLateral.Dock = DockStyle.Left;
            panelLateral.Location = new Point(0, 74);
            panelLateral.Margin = new Padding(4);
            panelLateral.Name = "panelLateral";
            panelLateral.Size = new Size(232, 801);
            panelLateral.TabIndex = 1;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMenu.Location = new Point(19, 19);
            lblMenu.Margin = new Padding(4, 0, 4, 0);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(72, 28);
            lblMenu.TabIndex = 0;
            lblMenu.Text = "MENÚ";
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(44, 62, 80);
            btnDashboard.ForeColor = SystemColors.ButtonHighlight;
            btnDashboard.Location = new Point(19, 69);
            btnDashboard.Margin = new Padding(4);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(188, 50);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "DASHBOARD";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnPrestamos
            // 
            btnPrestamos.BackColor = Color.FromArgb(44, 62, 80);
            btnPrestamos.ForeColor = SystemColors.ButtonHighlight;
            btnPrestamos.Location = new Point(19, 129);
            btnPrestamos.Margin = new Padding(4);
            btnPrestamos.Name = "btnPrestamos";
            btnPrestamos.Size = new Size(188, 50);
            btnPrestamos.TabIndex = 2;
            btnPrestamos.Text = "PRÉSTAMOS";
            btnPrestamos.UseVisualStyleBackColor = false;
            // 
            // btnDevoluciones
            // 
            btnDevoluciones.BackColor = Color.FromArgb(44, 62, 80);
            btnDevoluciones.ForeColor = SystemColors.ButtonHighlight;
            btnDevoluciones.Location = new Point(19, 189);
            btnDevoluciones.Margin = new Padding(4);
            btnDevoluciones.Name = "btnDevoluciones";
            btnDevoluciones.Size = new Size(188, 50);
            btnDevoluciones.TabIndex = 3;
            btnDevoluciones.Text = "DEVOLUCIONES";
            btnDevoluciones.UseVisualStyleBackColor = false;
            // 
            // btnMateriales
            // 
            btnMateriales.BackColor = Color.FromArgb(44, 62, 80);
            btnMateriales.ForeColor = SystemColors.ButtonHighlight;
            btnMateriales.Location = new Point(19, 249);
            btnMateriales.Margin = new Padding(4);
            btnMateriales.Name = "btnMateriales";
            btnMateriales.Size = new Size(188, 50);
            btnMateriales.TabIndex = 4;
            btnMateriales.Text = "MATERIALES";
            btnMateriales.UseVisualStyleBackColor = false;
            // 
            // btnLabs
            // 
            btnLabs.BackColor = Color.FromArgb(44, 62, 80);
            btnLabs.ForeColor = SystemColors.ButtonHighlight;
            btnLabs.Location = new Point(19, 309);
            btnLabs.Margin = new Padding(4);
            btnLabs.Name = "btnLabs";
            btnLabs.Size = new Size(188, 50);
            btnLabs.TabIndex = 5;
            btnLabs.Text = "LABS.";
            btnLabs.UseVisualStyleBackColor = false;
            // 
            // btnLaborator
            // 
            btnLaborator.BackColor = Color.FromArgb(44, 62, 80);
            btnLaborator.ForeColor = SystemColors.ButtonHighlight;
            btnLaborator.Location = new Point(19, 369);
            btnLaborator.Margin = new Padding(4);
            btnLaborator.Name = "btnLaborator";
            btnLaborator.Size = new Size(188, 50);
            btnLaborator.TabIndex = 6;
            btnLaborator.Text = "LABORATOR.";
            btnLaborator.UseVisualStyleBackColor = false;
            // 
            // btnAlumnos
            // 
            btnAlumnos.BackColor = Color.FromArgb(44, 62, 80);
            btnAlumnos.ForeColor = SystemColors.ButtonHighlight;
            btnAlumnos.Location = new Point(19, 429);
            btnAlumnos.Margin = new Padding(4);
            btnAlumnos.Name = "btnAlumnos";
            btnAlumnos.Size = new Size(188, 50);
            btnAlumnos.TabIndex = 7;
            btnAlumnos.Text = "ALUMNOS";
            btnAlumnos.UseVisualStyleBackColor = false;
            // 
            // btnPendientes
            // 
            btnPendientes.BackColor = Color.FromArgb(44, 62, 80);
            btnPendientes.ForeColor = SystemColors.ButtonHighlight;
            btnPendientes.Location = new Point(19, 489);
            btnPendientes.Margin = new Padding(4);
            btnPendientes.Name = "btnPendientes";
            btnPendientes.Size = new Size(188, 50);
            btnPendientes.TabIndex = 8;
            btnPendientes.Text = "PENDIENTES";
            btnPendientes.UseVisualStyleBackColor = false;
            // 
            // pnlcontenedor
            // 
            pnlcontenedor.BackColor = Color.White;
            pnlcontenedor.Dock = DockStyle.Fill;
            pnlcontenedor.Location = new Point(232, 74);
            pnlcontenedor.Margin = new Padding(4);
            pnlcontenedor.Name = "pnlcontenedor";
            pnlcontenedor.Size = new Size(1143, 801);
            pnlcontenedor.TabIndex = 2;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1375, 875);
            Controls.Add(pnlcontenedor);
            Controls.Add(panelLateral);
            Controls.Add(panelTop);
            Margin = new Padding(4);
            Name = "Menu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SCIP Menú Principal";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelLateral.ResumeLayout(false);
            panelLateral.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label lblLogo;
        private Label lblUsuario;
        private Button btnCerrar;
        private Panel panelLateral;
        private Label lblMenu;
        private Button btnDashboard;
        private Button btnPrestamos;
        private Button btnDevoluciones;
        private Button btnMateriales;
        private Button btnLabs;
        private Button btnLaborator;
        private Button btnAlumnos;
        private Button btnPendientes;
        private Panel pnlcontenedor;
    }
}
