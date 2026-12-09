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
            btnMateriales = new Button();
            btnLabs = new Button();
            btnLaborator = new Button();
            btnAlumnos = new Button();
            btnPendientes = new Button();
            groupTrabajo = new GroupBox();
            panelActivos = new Panel();
            lblActivos = new Label();
            panelAtrasos = new Panel();
            lblAtrasos = new Label();
            panelBajas = new Panel();
            lblBajas = new Label();
            panelEstatus = new Panel();
            lblEstatus = new Label();
            dgvPrestamos = new DataGridView();
            colFolio = new DataGridViewTextBoxColumn();
            colAlumno = new DataGridViewTextBoxColumn();
            colMaterial = new DataGridViewTextBoxColumn();
            colEstatus = new DataGridViewTextBoxColumn();
            menuStrip1 = new MenuStrip();
            contextMenuStrip1 = new ContextMenuStrip(components);
            panelTop.SuspendLayout();
            panelLateral.SuspendLayout();
            groupTrabajo.SuspendLayout();
            panelActivos.SuspendLayout();
            panelAtrasos.SuspendLayout();
            panelBajas.SuspendLayout();
            panelEstatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.Transparent;
            panelTop.BorderStyle = BorderStyle.FixedSingle;
            panelTop.Controls.Add(lblLogo);
            panelTop.Controls.Add(lblUsuario);
            panelTop.Controls.Add(btnCerrar);
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(900, 60);
            panelTop.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.Location = new Point(15, 10);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(65, 32);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "SCIP";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(355, 22);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(206, 20);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Laboratorista / Administrador";
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(760, 13);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(120, 32);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar Sesión ";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // panelLateral
            // 
            panelLateral.BackColor = Color.WhiteSmoke;
            panelLateral.BorderStyle = BorderStyle.FixedSingle;
            panelLateral.Controls.Add(lblMenu);
            panelLateral.Controls.Add(btnDashboard);
            panelLateral.Controls.Add(btnPrestamos);
            panelLateral.Controls.Add(btnMateriales);
            panelLateral.Controls.Add(btnLabs);
            panelLateral.Controls.Add(btnLaborator);
            panelLateral.Controls.Add(btnAlumnos);
            panelLateral.Controls.Add(btnPendientes);
            panelLateral.Controls.Add(menuStrip1);
            panelLateral.Location = new Point(0, 60);
            panelLateral.Name = "panelLateral";
            panelLateral.Size = new Size(180, 500);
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
            // btnMateriales
            // 
            btnMateriales.Location = new Point(15, 151);
            btnMateriales.Name = "btnMateriales";
            btnMateriales.Size = new Size(150, 40);
            btnMateriales.TabIndex = 3;
            btnMateriales.Text = "MATERIALES";
            btnMateriales.UseVisualStyleBackColor = true;
            // 
            // btnLabs
            // 
            btnLabs.Location = new Point(15, 199);
            btnLabs.Name = "btnLabs";
            btnLabs.Size = new Size(150, 40);
            btnLabs.TabIndex = 4;
            btnLabs.Text = "LABS.";
            btnLabs.UseVisualStyleBackColor = true;
            // 
            // btnLaborator
            // 
            btnLaborator.Location = new Point(15, 247);
            btnLaborator.Name = "btnLaborator";
            btnLaborator.Size = new Size(150, 40);
            btnLaborator.TabIndex = 5;
            btnLaborator.Text = "LABORATOR.";
            btnLaborator.UseVisualStyleBackColor = true;
            // 
            // btnAlumnos
            // 
            btnAlumnos.Location = new Point(15, 295);
            btnAlumnos.Name = "btnAlumnos";
            btnAlumnos.Size = new Size(150, 40);
            btnAlumnos.TabIndex = 6;
            btnAlumnos.Text = "ALUMNOS";
            btnAlumnos.UseVisualStyleBackColor = true;
            // 
            // btnPendientes
            // 
            btnPendientes.Location = new Point(15, 343);
            btnPendientes.Name = "btnPendientes";
            btnPendientes.Size = new Size(150, 40);
            btnPendientes.TabIndex = 7;
            btnPendientes.Text = "PENDIENTES";
            btnPendientes.UseVisualStyleBackColor = true;
            // 
            // groupTrabajo
            // 
            groupTrabajo.Controls.Add(panelActivos);
            groupTrabajo.Controls.Add(panelAtrasos);
            groupTrabajo.Controls.Add(panelBajas);
            groupTrabajo.Controls.Add(panelEstatus);
            groupTrabajo.Controls.Add(dgvPrestamos);
            groupTrabajo.Location = new Point(190, 70);
            groupTrabajo.Name = "groupTrabajo";
            groupTrabajo.Size = new Size(690, 470);
            groupTrabajo.TabIndex = 2;
            groupTrabajo.TabStop = false;
            groupTrabajo.Text = "Dashboard";
            groupTrabajo.Enter += groupTrabajo_Enter;
            // 
            // panelActivos
            // 
            panelActivos.BackColor = Color.White;
            panelActivos.BorderStyle = BorderStyle.FixedSingle;
            panelActivos.Controls.Add(lblActivos);
            panelActivos.Location = new Point(18, 40);
            panelActivos.Name = "panelActivos";
            panelActivos.Size = new Size(150, 60);
            panelActivos.TabIndex = 0;
            // 
            // lblActivos
            // 
            lblActivos.Dock = DockStyle.Fill;
            lblActivos.Location = new Point(0, 0);
            lblActivos.Name = "lblActivos";
            lblActivos.Size = new Size(148, 58);
            lblActivos.TabIndex = 0;
            lblActivos.Text = "Activos";
            lblActivos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelAtrasos
            // 
            panelAtrasos.BackColor = Color.White;
            panelAtrasos.BorderStyle = BorderStyle.FixedSingle;
            panelAtrasos.Controls.Add(lblAtrasos);
            panelAtrasos.Location = new Point(183, 40);
            panelAtrasos.Name = "panelAtrasos";
            panelAtrasos.Size = new Size(150, 60);
            panelAtrasos.TabIndex = 1;
            // 
            // lblAtrasos
            // 
            lblAtrasos.Dock = DockStyle.Fill;
            lblAtrasos.Location = new Point(0, 0);
            lblAtrasos.Name = "lblAtrasos";
            lblAtrasos.Size = new Size(148, 58);
            lblAtrasos.TabIndex = 0;
            lblAtrasos.Text = "Atrasos";
            lblAtrasos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelBajas
            // 
            panelBajas.BackColor = Color.White;
            panelBajas.BorderStyle = BorderStyle.FixedSingle;
            panelBajas.Controls.Add(lblBajas);
            panelBajas.Location = new Point(348, 40);
            panelBajas.Name = "panelBajas";
            panelBajas.Size = new Size(150, 60);
            panelBajas.TabIndex = 2;
            // 
            // lblBajas
            // 
            lblBajas.Dock = DockStyle.Fill;
            lblBajas.Location = new Point(0, 0);
            lblBajas.Name = "lblBajas";
            lblBajas.Size = new Size(148, 58);
            lblBajas.TabIndex = 0;
            lblBajas.Text = "Bajas";
            lblBajas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelEstatus
            // 
            panelEstatus.BackColor = Color.White;
            panelEstatus.BorderStyle = BorderStyle.FixedSingle;
            panelEstatus.Controls.Add(lblEstatus);
            panelEstatus.Location = new Point(513, 40);
            panelEstatus.Name = "panelEstatus";
            panelEstatus.Size = new Size(150, 60);
            panelEstatus.TabIndex = 3;
            // 
            // lblEstatus
            // 
            lblEstatus.Dock = DockStyle.Fill;
            lblEstatus.Location = new Point(0, 0);
            lblEstatus.Name = "lblEstatus";
            lblEstatus.Size = new Size(148, 58);
            lblEstatus.TabIndex = 0;
            lblEstatus.Text = "Estatus";
            lblEstatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvPrestamos
            // 
            dgvPrestamos.AllowUserToAddRows = false;
            dgvPrestamos.AllowUserToDeleteRows = false;
            dgvPrestamos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrestamos.Columns.AddRange(new DataGridViewColumn[] { colFolio, colAlumno, colMaterial, colEstatus });
            dgvPrestamos.Location = new Point(18, 120);
            dgvPrestamos.Name = "dgvPrestamos";
            dgvPrestamos.ReadOnly = true;
            dgvPrestamos.RowHeadersVisible = false;
            dgvPrestamos.RowHeadersWidth = 51;
            dgvPrestamos.Size = new Size(645, 320);
            dgvPrestamos.TabIndex = 4;
            // 
            // colFolio
            // 
            colFolio.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colFolio.HeaderText = "Folio";
            colFolio.MinimumWidth = 6;
            colFolio.Name = "colFolio";
            colFolio.ReadOnly = true;
            // 
            // colAlumno
            // 
            colAlumno.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colAlumno.HeaderText = "Alumno";
            colAlumno.MinimumWidth = 6;
            colAlumno.Name = "colAlumno";
            colAlumno.ReadOnly = true;
            // 
            // colMaterial
            // 
            colMaterial.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMaterial.HeaderText = "Material";
            colMaterial.MinimumWidth = 6;
            colMaterial.Name = "colMaterial";
            colMaterial.ReadOnly = true;
            // 
            // colEstatus
            // 
            colEstatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colEstatus.HeaderText = "Estatus";
            colEstatus.MinimumWidth = 6;
            colEstatus.Name = "colEstatus";
            colEstatus.ReadOnly = true;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(178, 24);
            menuStrip1.TabIndex = 8;
            menuStrip1.Text = "menuStrip1";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Controls.Add(groupTrabajo);
            Controls.Add(panelLateral);
            Controls.Add(panelTop);
            MainMenuStrip = menuStrip1;
            Name = "Menu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SCIP Menú Principal";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelLateral.ResumeLayout(false);
            panelLateral.PerformLayout();
            groupTrabajo.ResumeLayout(false);
            panelActivos.ResumeLayout(false);
            panelAtrasos.ResumeLayout(false);
            panelBajas.ResumeLayout(false);
            panelEstatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).EndInit();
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
        private Button btnMateriales;
        private Button btnLabs;
        private Button btnLaborator;
        private Button btnAlumnos;
        private Button btnPendientes;
        private GroupBox groupTrabajo;
        private Panel panelActivos;
        private Label lblActivos;
        private Panel panelAtrasos;
        private Label lblAtrasos;
        private Panel panelBajas;
        private Label lblBajas;
        private Panel panelEstatus;
        private Label lblEstatus;
        private DataGridView dgvPrestamos;
        private DataGridViewTextBoxColumn colFolio;
        private DataGridViewTextBoxColumn colAlumno;
        private DataGridViewTextBoxColumn colMaterial;
        private DataGridViewTextBoxColumn colEstatus;
        private MenuStrip menuStrip1;
        private ContextMenuStrip contextMenuStrip1;
    }
}
