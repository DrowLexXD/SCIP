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
            components = new System.ComponentModel.Container();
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
            panelTop.BackColor = Color.White;
            panelTop.BorderStyle = BorderStyle.FixedSingle;
            panelTop.Controls.Add(lblLogo);
            panelTop.Controls.Add(lblUsuario);
            panelTop.Controls.Add(btnCerrar);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1100, 60);
            panelTop.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.Location = new Point(15, 13);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(65, 32);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "SCIP";
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.Location = new Point(680, 16);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(300, 28);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario";
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrar.Location = new Point(990, 14);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(95, 32);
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
            panelLateral.Location = new Point(0, 60);
            panelLateral.Name = "panelLateral";
            panelLateral.Size = new Size(180, 640);
            panelLateral.TabIndex = 1;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMenu.Location = new Point(15, 15);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(60, 23);
            lblMenu.TabIndex = 0;
            lblMenu.Text = "MENÚ";
            // 
            // btnDashboard
            // 
            btnDashboard.Location = new Point(15, 55);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(150, 40);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "DASHBOARD";
            btnDashboard.UseVisualStyleBackColor = true;
            // 
            // btnPrestamos
            // 
            btnPrestamos.Location = new Point(15, 103);
            btnPrestamos.Name = "btnPrestamos";
            btnPrestamos.Size = new Size(150, 40);
            btnPrestamos.TabIndex = 2;
            btnPrestamos.Text = "PRÉSTAMOS";
            btnPrestamos.UseVisualStyleBackColor = true;
            // 
            // btnDevoluciones
            // 
            btnDevoluciones.Location = new Point(15, 151);
            btnDevoluciones.Name = "btnDevoluciones";
            btnDevoluciones.Size = new Size(150, 40);
            btnDevoluciones.TabIndex = 3;
            btnDevoluciones.Text = "DEVOLUCIONES";
            btnDevoluciones.UseVisualStyleBackColor = true;
            // 
            // btnMateriales
            // 
            btnMateriales.Location = new Point(15, 199);
            btnMateriales.Name = "btnMateriales";
            btnMateriales.Size = new Size(150, 40);
            btnMateriales.TabIndex = 4;
            btnMateriales.Text = "MATERIALES";
            btnMateriales.UseVisualStyleBackColor = true;
            // 
            // btnLabs
            // 
            btnLabs.Location = new Point(15, 247);
            btnLabs.Name = "btnLabs";
            btnLabs.Size = new Size(150, 40);
            btnLabs.TabIndex = 5;
            btnLabs.Text = "LABS.";
            btnLabs.UseVisualStyleBackColor = true;
            // 
            // btnLaborator
            // 
            btnLaborator.Location = new Point(15, 295);
            btnLaborator.Name = "btnLaborator";
            btnLaborator.Size = new Size(150, 40);
            btnLaborator.TabIndex = 6;
            btnLaborator.Text = "LABORATOR.";
            btnLaborator.UseVisualStyleBackColor = true;
            // 
            // btnAlumnos
            // 
            btnAlumnos.Location = new Point(15, 343);
            btnAlumnos.Name = "btnAlumnos";
            btnAlumnos.Size = new Size(150, 40);
            btnAlumnos.TabIndex = 7;
            btnAlumnos.Text = "ALUMNOS";
            btnAlumnos.UseVisualStyleBackColor = true;
            // 
            // btnPendientes
            // 
            btnPendientes.Location = new Point(15, 391);
            btnPendientes.Name = "btnPendientes";
            btnPendientes.Size = new Size(150, 40);
            btnPendientes.TabIndex = 8;
            btnPendientes.Text = "PENDIENTES";
            btnPendientes.UseVisualStyleBackColor = true;
            // 
            // pnlcontenedor
            // 
            pnlcontenedor.BackColor = Color.White;
            pnlcontenedor.Dock = DockStyle.Fill;
            pnlcontenedor.Location = new Point(180, 60);
            pnlcontenedor.Name = "pnlcontenedor";
            pnlcontenedor.Size = new Size(920, 640);
            pnlcontenedor.TabIndex = 2;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(pnlcontenedor);
            Controls.Add(panelLateral);
            Controls.Add(panelTop);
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
