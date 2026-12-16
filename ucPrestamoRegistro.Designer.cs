using System.Drawing;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    partial class ucPrestamoRegistro
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layoutPrincipal = new TableLayoutPanel();
            grpDatos = new GroupBox();
            lblFolio = new Label();
            txtFolio = new TextBox();
            lblMatricula = new Label();
            txtMatricula = new TextBox();
            lblAlumno = new Label();
            txtAlumno = new TextBox();
            lblFechaPrestamo = new Label();
            dtpFechaPrestamo = new DateTimePicker();
            lblFechaDevolucion = new Label();
            dtpFechaDevolucion = new DateTimePicker();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            grpEjemplares = new GroupBox();
            layoutEjemplares = new TableLayoutPanel();
            panelSelectores = new Panel();
            lblMaterial = new Label();
            cmbMaterial = new ComboBox();
            lblEjemplar = new Label();
            cmbEjemplar = new ComboBox();
            btnAgregar = new Button();
            dgvEjemplares = new DataGridView();
            colEjemplar = new DataGridViewTextBoxColumn();
            colClave = new DataGridViewTextBoxColumn();
            colMaterial = new DataGridViewTextBoxColumn();
            colLaboratorio = new DataGridViewTextBoxColumn();
            colQuitar = new DataGridViewButtonColumn();
            panelBotones = new FlowLayoutPanel();
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            layoutPrincipal.SuspendLayout();
            grpDatos.SuspendLayout();
            grpEjemplares.SuspendLayout();
            layoutEjemplares.SuspendLayout();
            panelSelectores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEjemplares).BeginInit();
            panelBotones.SuspendLayout();
            SuspendLayout();
            // 
            // layoutPrincipal
            // 
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(grpDatos, 0, 0);
            layoutPrincipal.Controls.Add(grpEjemplares, 0, 1);
            layoutPrincipal.Controls.Add(panelBotones, 0, 2);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Location = new Point(0, 0);
            layoutPrincipal.Margin = new Padding(0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.RowCount = 3;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            layoutPrincipal.Size = new Size(900, 600);
            layoutPrincipal.TabIndex = 0;
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(lblFolio);
            grpDatos.Controls.Add(txtFolio);
            grpDatos.Controls.Add(lblMatricula);
            grpDatos.Controls.Add(txtMatricula);
            grpDatos.Controls.Add(lblAlumno);
            grpDatos.Controls.Add(txtAlumno);
            grpDatos.Controls.Add(lblFechaPrestamo);
            grpDatos.Controls.Add(dtpFechaPrestamo);
            grpDatos.Controls.Add(lblFechaDevolucion);
            grpDatos.Controls.Add(dtpFechaDevolucion);
            grpDatos.Controls.Add(lblObservaciones);
            grpDatos.Controls.Add(txtObservaciones);
            grpDatos.Dock = DockStyle.Fill;
            grpDatos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDatos.ForeColor = Color.FromArgb(44, 62, 80);
            grpDatos.Location = new Point(10, 8);
            grpDatos.Margin = new Padding(10, 8, 10, 4);
            grpDatos.Name = "grpDatos";
            grpDatos.Padding = new Padding(8);
            grpDatos.Size = new Size(880, 158);
            grpDatos.TabIndex = 0;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del Préstamo";
            // 
            // lblFolio
            // 
            lblFolio.AutoSize = true;
            lblFolio.Font = new Font("Segoe UI", 9F);
            lblFolio.ForeColor = Color.FromArgb(70, 78, 84);
            lblFolio.Location = new Point(12, 22);
            lblFolio.Name = "lblFolio";
            lblFolio.Size = new Size(45, 20);
            lblFolio.TabIndex = 0;
            lblFolio.Text = "Folio";
            // 
            // txtFolio
            // 
            txtFolio.Location = new Point(12, 44);
            txtFolio.Name = "txtFolio";
            txtFolio.ReadOnly = true;
            txtFolio.Size = new Size(120, 27);
            txtFolio.TabIndex = 1;
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Font = new Font("Segoe UI", 9F);
            lblMatricula.ForeColor = Color.FromArgb(70, 78, 84);
            lblMatricula.Location = new Point(144, 22);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(73, 20);
            lblMatricula.TabIndex = 2;
            lblMatricula.Text = "Matrícula";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(144, 44);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(120, 27);
            txtMatricula.TabIndex = 3;
            // 
            // lblAlumno
            // 
            lblAlumno.AutoSize = true;
            lblAlumno.Font = new Font("Segoe UI", 9F);
            lblAlumno.ForeColor = Color.FromArgb(70, 78, 84);
            lblAlumno.Location = new Point(276, 22);
            lblAlumno.Name = "lblAlumno";
            lblAlumno.Size = new Size(62, 20);
            lblAlumno.TabIndex = 4;
            lblAlumno.Text = "Alumno";
            // 
            // txtAlumno
            // 
            txtAlumno.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAlumno.Location = new Point(276, 44);
            txtAlumno.Name = "txtAlumno";
            txtAlumno.Size = new Size(591, 27);
            txtAlumno.TabIndex = 5;
            // 
            // lblFechaPrestamo
            // 
            lblFechaPrestamo.AutoSize = true;
            lblFechaPrestamo.Font = new Font("Segoe UI", 9F);
            lblFechaPrestamo.ForeColor = Color.FromArgb(70, 78, 84);
            lblFechaPrestamo.Location = new Point(12, 86);
            lblFechaPrestamo.Name = "lblFechaPrestamo";
            lblFechaPrestamo.Size = new Size(118, 20);
            lblFechaPrestamo.TabIndex = 6;
            lblFechaPrestamo.Text = "F. Préstamo";
            // 
            // dtpFechaPrestamo
            // 
            dtpFechaPrestamo.Format = DateTimePickerFormat.Short;
            dtpFechaPrestamo.Location = new Point(12, 108);
            dtpFechaPrestamo.Name = "dtpFechaPrestamo";
            dtpFechaPrestamo.Size = new Size(150, 27);
            dtpFechaPrestamo.TabIndex = 7;
            // 
            // lblFechaDevolucion
            // 
            lblFechaDevolucion.AutoSize = true;
            lblFechaDevolucion.Font = new Font("Segoe UI", 9F);
            lblFechaDevolucion.ForeColor = Color.FromArgb(70, 78, 84);
            lblFechaDevolucion.Location = new Point(174, 86);
            lblFechaDevolucion.Name = "lblFechaDevolucion";
            lblFechaDevolucion.Size = new Size(126, 20);
            lblFechaDevolucion.TabIndex = 8;
            lblFechaDevolucion.Text = "F. Devolución";
            // 
            // dtpFechaDevolucion
            // 
            dtpFechaDevolucion.Format = DateTimePickerFormat.Short;
            dtpFechaDevolucion.Location = new Point(174, 108);
            dtpFechaDevolucion.Name = "dtpFechaDevolucion";
            dtpFechaDevolucion.Size = new Size(150, 27);
            dtpFechaDevolucion.TabIndex = 9;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Segoe UI", 9F);
            lblObservaciones.ForeColor = Color.FromArgb(70, 78, 84);
            lblObservaciones.Location = new Point(338, 86);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(106, 20);
            lblObservaciones.TabIndex = 10;
            lblObservaciones.Text = "Observaciones";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtObservaciones.Location = new Point(338, 108);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.ScrollBars = ScrollBars.Vertical;
            txtObservaciones.Size = new Size(529, 38);
            txtObservaciones.TabIndex = 11;
            // 
            // grpEjemplares
            // 
            grpEjemplares.Controls.Add(layoutEjemplares);
            grpEjemplares.Dock = DockStyle.Fill;
            grpEjemplares.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpEjemplares.ForeColor = Color.FromArgb(44, 62, 80);
            grpEjemplares.Location = new Point(10, 154);
            grpEjemplares.Margin = new Padding(10, 4, 10, 4);
            grpEjemplares.Name = "grpEjemplares";
            grpEjemplares.Padding = new Padding(8);
            grpEjemplares.Size = new Size(880, 384);
            grpEjemplares.TabIndex = 1;
            grpEjemplares.TabStop = false;
            grpEjemplares.Text = "Agregar Ejemplares";
            // 
            // layoutEjemplares
            // 
            layoutEjemplares.ColumnCount = 1;
            layoutEjemplares.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutEjemplares.Controls.Add(panelSelectores, 0, 0);
            layoutEjemplares.Controls.Add(dgvEjemplares, 0, 1);
            layoutEjemplares.Dock = DockStyle.Fill;
            layoutEjemplares.Location = new Point(8, 28);
            layoutEjemplares.Margin = new Padding(0);
            layoutEjemplares.Name = "layoutEjemplares";
            layoutEjemplares.RowCount = 2;
            layoutEjemplares.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            layoutEjemplares.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutEjemplares.Size = new Size(864, 348);
            layoutEjemplares.TabIndex = 0;
            // 
            // panelSelectores
            // 
            panelSelectores.Controls.Add(lblMaterial);
            panelSelectores.Controls.Add(cmbMaterial);
            panelSelectores.Controls.Add(lblEjemplar);
            panelSelectores.Controls.Add(cmbEjemplar);
            panelSelectores.Controls.Add(btnAgregar);
            panelSelectores.Dock = DockStyle.Fill;
            panelSelectores.Location = new Point(0, 0);
            panelSelectores.Margin = new Padding(0);
            panelSelectores.Name = "panelSelectores";
            panelSelectores.Size = new Size(864, 62);
            panelSelectores.TabIndex = 0;
            // 
            // lblMaterial
            // 
            lblMaterial.AutoSize = true;
            lblMaterial.Font = new Font("Segoe UI", 9F);
            lblMaterial.ForeColor = Color.FromArgb(70, 78, 84);
            lblMaterial.Location = new Point(2, 2);
            lblMaterial.Name = "lblMaterial";
            lblMaterial.Size = new Size(62, 20);
            lblMaterial.TabIndex = 0;
            lblMaterial.Text = "Material";
            // 
            // cmbMaterial
            // 
            cmbMaterial.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMaterial.FormattingEnabled = true;
            cmbMaterial.Location = new Point(2, 24);
            cmbMaterial.Name = "cmbMaterial";
            cmbMaterial.Size = new Size(320, 28);
            cmbMaterial.TabIndex = 1;
            // 
            // lblEjemplar
            // 
            lblEjemplar.AutoSize = true;
            lblEjemplar.Font = new Font("Segoe UI", 9F);
            lblEjemplar.ForeColor = Color.FromArgb(70, 78, 84);
            lblEjemplar.Location = new Point(334, 2);
            lblEjemplar.Name = "lblEjemplar";
            lblEjemplar.Size = new Size(63, 20);
            lblEjemplar.TabIndex = 2;
            lblEjemplar.Text = "Ejemplar";
            // 
            // cmbEjemplar
            // 
            cmbEjemplar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEjemplar.FormattingEnabled = true;
            cmbEjemplar.Location = new Point(334, 24);
            cmbEjemplar.Name = "cmbEjemplar";
            cmbEjemplar.Size = new Size(140, 28);
            cmbEjemplar.TabIndex = 3;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(486, 23);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(100, 30);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            // 
            // dgvEjemplares
            // 
            dgvEjemplares.AllowUserToAddRows = false;
            dgvEjemplares.AllowUserToDeleteRows = false;
            dgvEjemplares.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEjemplares.BackgroundColor = Color.White;
            dgvEjemplares.BorderStyle = BorderStyle.None;
            dgvEjemplares.ColumnHeadersHeight = 32;
            dgvEjemplares.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEjemplares.Columns.AddRange(new DataGridViewColumn[] { colEjemplar, colClave, colMaterial, colLaboratorio, colQuitar });
            dgvEjemplares.Dock = DockStyle.Fill;
            dgvEjemplares.EnableHeadersVisualStyles = false;
            dgvEjemplares.Location = new Point(0, 62);
            dgvEjemplares.Margin = new Padding(0);
            dgvEjemplares.MultiSelect = false;
            dgvEjemplares.Name = "dgvEjemplares";
            dgvEjemplares.RowHeadersVisible = false;
            dgvEjemplares.RowHeadersWidth = 51;
            dgvEjemplares.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEjemplares.Size = new Size(864, 286);
            dgvEjemplares.TabIndex = 1;
            // 
            // colEjemplar
            // 
            colEjemplar.FillWeight = 15F;
            colEjemplar.HeaderText = "Ejemplar";
            colEjemplar.MinimumWidth = 6;
            colEjemplar.Name = "colEjemplar";
            colEjemplar.ReadOnly = true;
            // 
            // colClave
            // 
            colClave.FillWeight = 15F;
            colClave.HeaderText = "Clave";
            colClave.MinimumWidth = 6;
            colClave.Name = "colClave";
            colClave.ReadOnly = true;
            // 
            // colMaterial
            // 
            colMaterial.FillWeight = 38F;
            colMaterial.HeaderText = "Material / Descripción";
            colMaterial.MinimumWidth = 6;
            colMaterial.Name = "colMaterial";
            colMaterial.ReadOnly = true;
            // 
            // colLaboratorio
            // 
            colLaboratorio.FillWeight = 18F;
            colLaboratorio.HeaderText = "Laboratorio";
            colLaboratorio.MinimumWidth = 6;
            colLaboratorio.Name = "colLaboratorio";
            colLaboratorio.ReadOnly = true;
            // 
            // colQuitar
            // 
            colQuitar.FillWeight = 14F;
            colQuitar.FlatStyle = FlatStyle.Flat;
            colQuitar.HeaderText = "";
            colQuitar.MinimumWidth = 6;
            colQuitar.Name = "colQuitar";
            colQuitar.Text = "Quitar";
            colQuitar.UseColumnTextForButtonValue = true;
            // 
            // panelBotones
            // 
            panelBotones.Controls.Add(btnRegistrar);
            panelBotones.Controls.Add(btnLimpiar);
            panelBotones.Dock = DockStyle.Fill;
            panelBotones.FlowDirection = FlowDirection.LeftToRight;
            panelBotones.Location = new Point(0, 542);
            panelBotones.Margin = new Padding(0);
            panelBotones.Name = "panelBotones";
            panelBotones.Padding = new Padding(12, 8, 12, 8);
            panelBotones.Size = new Size(900, 58);
            panelBotones.TabIndex = 2;
            panelBotones.WrapContents = false;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegistrar.Location = new Point(12, 8);
            btnRegistrar.Margin = new Padding(0, 0, 10, 0);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(170, 38);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar Préstamo";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.Location = new Point(192, 8);
            btnLimpiar.Margin = new Padding(0);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 38);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // ucPrestamoRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            Controls.Add(layoutPrincipal);
            Name = "ucPrestamoRegistro";
            Size = new Size(900, 600);
            layoutPrincipal.ResumeLayout(false);
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            grpEjemplares.ResumeLayout(false);
            layoutEjemplares.ResumeLayout(false);
            panelSelectores.ResumeLayout(false);
            panelSelectores.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEjemplares).EndInit();
            panelBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutPrincipal;
        private GroupBox grpDatos;
        private Label lblFolio;
        private TextBox txtFolio;
        private Label lblMatricula;
        private TextBox txtMatricula;
        private Label lblAlumno;
        private TextBox txtAlumno;
        private Label lblFechaPrestamo;
        private DateTimePicker dtpFechaPrestamo;
        private Label lblFechaDevolucion;
        private DateTimePicker dtpFechaDevolucion;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private GroupBox grpEjemplares;
        private TableLayoutPanel layoutEjemplares;
        private Panel panelSelectores;
        private Label lblMaterial;
        private ComboBox cmbMaterial;
        private Label lblEjemplar;
        private ComboBox cmbEjemplar;
        private Button btnAgregar;
        private DataGridView dgvEjemplares;
        private DataGridViewTextBoxColumn colEjemplar;
        private DataGridViewTextBoxColumn colClave;
        private DataGridViewTextBoxColumn colMaterial;
        private DataGridViewTextBoxColumn colLaboratorio;
        private DataGridViewButtonColumn colQuitar;
        private FlowLayoutPanel panelBotones;
        private Button btnRegistrar;
        private Button btnLimpiar;
    }
}
