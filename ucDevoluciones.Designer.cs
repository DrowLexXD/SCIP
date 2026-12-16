using System.Drawing;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    partial class ucDevoluciones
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
            btnBuscar = new Button();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblEstatus = new Label();
            txtEstatus = new TextBox();
            lblFechaPrestamo = new Label();
            txtFechaPrestamo = new TextBox();
            lblFechaLimite = new Label();
            txtFechaLimite = new TextBox();
            grpEjemplares = new GroupBox();
            dgvEjemplares = new DataGridView();
            colEntregar = new DataGridViewCheckBoxColumn();
            colEjemplar = new DataGridViewTextBoxColumn();
            colClave = new DataGridViewTextBoxColumn();
            colMaterial = new DataGridViewTextBoxColumn();
            colCosto = new DataGridViewTextBoxColumn();
            grpDetalles = new GroupBox();
            lblEstatusEntrega = new Label();
            txtEstatusEntrega = new TextBox();
            chkDano = new CheckBox();
            chkExtravio = new CheckBox();
            chkAdeudoCubierto = new CheckBox();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            panelBotones = new FlowLayoutPanel();
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            layoutPrincipal.SuspendLayout();
            grpDatos.SuspendLayout();
            grpEjemplares.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEjemplares).BeginInit();
            grpDetalles.SuspendLayout();
            panelBotones.SuspendLayout();
            SuspendLayout();
            // 
            // layoutPrincipal
            // 
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(grpDatos, 0, 0);
            layoutPrincipal.Controls.Add(grpEjemplares, 0, 1);
            layoutPrincipal.Controls.Add(grpDetalles, 0, 2);
            layoutPrincipal.Controls.Add(panelBotones, 0, 3);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Location = new Point(0, 0);
            layoutPrincipal.Margin = new Padding(0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.RowCount = 4;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 188F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 250F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            layoutPrincipal.Size = new Size(1125, 750);
            layoutPrincipal.TabIndex = 0;
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(lblFolio);
            grpDatos.Controls.Add(txtFolio);
            grpDatos.Controls.Add(btnBuscar);
            grpDatos.Controls.Add(lblNombre);
            grpDatos.Controls.Add(txtNombre);
            grpDatos.Controls.Add(lblEstatus);
            grpDatos.Controls.Add(txtEstatus);
            grpDatos.Controls.Add(lblFechaPrestamo);
            grpDatos.Controls.Add(txtFechaPrestamo);
            grpDatos.Controls.Add(lblFechaLimite);
            grpDatos.Controls.Add(txtFechaLimite);
            grpDatos.Dock = DockStyle.Fill;
            grpDatos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDatos.ForeColor = Color.FromArgb(44, 62, 80);
            grpDatos.Location = new Point(12, 10);
            grpDatos.Margin = new Padding(12, 10, 12, 5);
            grpDatos.Name = "grpDatos";
            grpDatos.Padding = new Padding(10, 10, 10, 10);
            grpDatos.Size = new Size(1101, 173);
            grpDatos.TabIndex = 0;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del Préstamo";
            grpDatos.Enter += grpDatos_Enter;
            // 
            // lblFolio
            // 
            lblFolio.AutoSize = true;
            lblFolio.Font = new Font("Segoe UI", 9F);
            lblFolio.ForeColor = Color.FromArgb(70, 78, 84);
            lblFolio.Location = new Point(15, 34);
            lblFolio.Margin = new Padding(4, 0, 4, 0);
            lblFolio.Name = "lblFolio";
            lblFolio.Size = new Size(51, 25);
            lblFolio.TabIndex = 0;
            lblFolio.Text = "Folio";
            // 
            // txtFolio
            // 
            txtFolio.Location = new Point(14, 63);
            txtFolio.Margin = new Padding(4, 4, 4, 4);
            txtFolio.Name = "txtFolio";
            txtFolio.Size = new Size(149, 31);
            txtFolio.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(192, 58);
            btnBuscar.Margin = new Padding(4, 4, 4, 4);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(112, 36);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F);
            lblNombre.ForeColor = Color.FromArgb(70, 78, 84);
            lblNombre.Location = new Point(326, 34);
            lblNombre.Margin = new Padding(4, 0, 4, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(78, 25);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(326, 63);
            txtNombre.Margin = new Padding(4, 4, 4, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.ReadOnly = true;
            txtNombre.Size = new Size(299, 31);
            txtNombre.TabIndex = 4;
            // 
            // lblEstatus
            // 
            lblEstatus.AutoSize = true;
            lblEstatus.Font = new Font("Segoe UI", 9F);
            lblEstatus.ForeColor = Color.FromArgb(70, 78, 84);
            lblEstatus.Location = new Point(665, 34);
            lblEstatus.Margin = new Padding(4, 0, 4, 0);
            lblEstatus.Name = "lblEstatus";
            lblEstatus.Size = new Size(68, 25);
            lblEstatus.TabIndex = 5;
            lblEstatus.Text = "Estatus";
            // 
            // txtEstatus
            // 
            txtEstatus.Location = new Point(665, 63);
            txtEstatus.Margin = new Padding(4, 4, 4, 4);
            txtEstatus.Name = "txtEstatus";
            txtEstatus.ReadOnly = true;
            txtEstatus.Size = new Size(186, 31);
            txtEstatus.TabIndex = 6;
            // 
            // lblFechaPrestamo
            // 
            lblFechaPrestamo.AutoSize = true;
            lblFechaPrestamo.Font = new Font("Segoe UI", 9F);
            lblFechaPrestamo.ForeColor = Color.FromArgb(70, 78, 84);
            lblFechaPrestamo.Location = new Point(15, 99);
            lblFechaPrestamo.Margin = new Padding(4, 0, 4, 0);
            lblFechaPrestamo.Name = "lblFechaPrestamo";
            lblFechaPrestamo.Size = new Size(137, 25);
            lblFechaPrestamo.TabIndex = 7;
            lblFechaPrestamo.Text = "Fecha Préstamo";
            // 
            // txtFechaPrestamo
            // 
            txtFechaPrestamo.Location = new Point(15, 128);
            txtFechaPrestamo.Margin = new Padding(4, 4, 4, 4);
            txtFechaPrestamo.Name = "txtFechaPrestamo";
            txtFechaPrestamo.ReadOnly = true;
            txtFechaPrestamo.Size = new Size(186, 31);
            txtFechaPrestamo.TabIndex = 8;
            // 
            // lblFechaLimite
            // 
            lblFechaLimite.AutoSize = true;
            lblFechaLimite.Font = new Font("Segoe UI", 9F);
            lblFechaLimite.ForeColor = Color.FromArgb(70, 78, 84);
            lblFechaLimite.Location = new Point(227, 99);
            lblFechaLimite.Margin = new Padding(4, 0, 4, 0);
            lblFechaLimite.Name = "lblFechaLimite";
            lblFechaLimite.Size = new Size(109, 25);
            lblFechaLimite.TabIndex = 9;
            lblFechaLimite.Text = "Fecha Límite";
            // 
            // txtFechaLimite
            // 
            txtFechaLimite.Location = new Point(218, 128);
            txtFechaLimite.Margin = new Padding(4, 4, 4, 4);
            txtFechaLimite.Name = "txtFechaLimite";
            txtFechaLimite.ReadOnly = true;
            txtFechaLimite.Size = new Size(186, 31);
            txtFechaLimite.TabIndex = 10;
            // 
            // grpEjemplares
            // 
            grpEjemplares.Controls.Add(dgvEjemplares);
            grpEjemplares.Dock = DockStyle.Fill;
            grpEjemplares.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpEjemplares.ForeColor = Color.FromArgb(44, 62, 80);
            grpEjemplares.Location = new Point(12, 193);
            grpEjemplares.Margin = new Padding(12, 5, 12, 5);
            grpEjemplares.Name = "grpEjemplares";
            grpEjemplares.Padding = new Padding(10, 10, 10, 10);
            grpEjemplares.Size = new Size(1101, 230);
            grpEjemplares.TabIndex = 1;
            grpEjemplares.TabStop = false;
            grpEjemplares.Text = "Ejemplares Prestados";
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
            dgvEjemplares.Columns.AddRange(new DataGridViewColumn[] { colEntregar, colEjemplar, colClave, colMaterial, colCosto });
            dgvEjemplares.Dock = DockStyle.Fill;
            dgvEjemplares.EnableHeadersVisualStyles = false;
            dgvEjemplares.Location = new Point(10, 34);
            dgvEjemplares.Margin = new Padding(4, 4, 4, 4);
            dgvEjemplares.MultiSelect = false;
            dgvEjemplares.Name = "dgvEjemplares";
            dgvEjemplares.RowHeadersVisible = false;
            dgvEjemplares.RowHeadersWidth = 51;
            dgvEjemplares.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEjemplares.Size = new Size(1081, 186);
            dgvEjemplares.TabIndex = 0;
            // 
            // colEntregar
            // 
            colEntregar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colEntregar.HeaderText = "Entregar";
            colEntregar.MinimumWidth = 6;
            colEntregar.Name = "colEntregar";
            colEntregar.Width = 80;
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
            colMaterial.FillWeight = 45F;
            colMaterial.HeaderText = "Material";
            colMaterial.MinimumWidth = 6;
            colMaterial.Name = "colMaterial";
            colMaterial.ReadOnly = true;
            // 
            // colCosto
            // 
            colCosto.FillWeight = 15F;
            colCosto.HeaderText = "Costo Dev.";
            colCosto.MinimumWidth = 6;
            colCosto.Name = "colCosto";
            colCosto.ReadOnly = true;
            // 
            // grpDetalles
            // 
            grpDetalles.Controls.Add(lblEstatusEntrega);
            grpDetalles.Controls.Add(txtEstatusEntrega);
            grpDetalles.Controls.Add(chkDano);
            grpDetalles.Controls.Add(chkExtravio);
            grpDetalles.Controls.Add(chkAdeudoCubierto);
            grpDetalles.Controls.Add(lblObservaciones);
            grpDetalles.Controls.Add(txtObservaciones);
            grpDetalles.Dock = DockStyle.Fill;
            grpDetalles.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDetalles.ForeColor = Color.FromArgb(44, 62, 80);
            grpDetalles.Location = new Point(12, 433);
            grpDetalles.Margin = new Padding(12, 5, 12, 5);
            grpDetalles.Name = "grpDetalles";
            grpDetalles.Padding = new Padding(10, 10, 10, 10);
            grpDetalles.Size = new Size(1101, 240);
            grpDetalles.TabIndex = 2;
            grpDetalles.TabStop = false;
            grpDetalles.Text = "Detalles de Entrega";
            // 
            // lblEstatusEntrega
            // 
            lblEstatusEntrega.AutoSize = true;
            lblEstatusEntrega.Font = new Font("Segoe UI", 9F);
            lblEstatusEntrega.ForeColor = Color.FromArgb(70, 78, 84);
            lblEstatusEntrega.Location = new Point(15, 22);
            lblEstatusEntrega.Margin = new Padding(4, 0, 4, 0);
            lblEstatusEntrega.Name = "lblEstatusEntrega";
            lblEstatusEntrega.Size = new Size(68, 25);
            lblEstatusEntrega.TabIndex = 0;
            lblEstatusEntrega.Text = "Estatus";
            // 
            // txtEstatusEntrega
            // 
            txtEstatusEntrega.Location = new Point(15, 48);
            txtEstatusEntrega.Margin = new Padding(4, 4, 4, 4);
            txtEstatusEntrega.Name = "txtEstatusEntrega";
            txtEstatusEntrega.ReadOnly = true;
            txtEstatusEntrega.Size = new Size(174, 31);
            txtEstatusEntrega.TabIndex = 1;
            // 
            // chkDano
            // 
            chkDano.AutoSize = true;
            chkDano.Font = new Font("Segoe UI", 9F);
            chkDano.ForeColor = Color.FromArgb(70, 78, 84);
            chkDano.Location = new Point(215, 50);
            chkDano.Margin = new Padding(4, 4, 4, 4);
            chkDano.Name = "chkDano";
            chkDano.Size = new Size(178, 29);
            chkDano.TabIndex = 2;
            chkDano.Text = "Daño en ejemplar";
            chkDano.UseVisualStyleBackColor = true;
            // 
            // chkExtravio
            // 
            chkExtravio.AutoSize = true;
            chkExtravio.Font = new Font("Segoe UI", 9F);
            chkExtravio.ForeColor = Color.FromArgb(70, 78, 84);
            chkExtravio.Location = new Point(395, 50);
            chkExtravio.Margin = new Padding(4, 4, 4, 4);
            chkExtravio.Name = "chkExtravio";
            chkExtravio.Size = new Size(100, 29);
            chkExtravio.TabIndex = 3;
            chkExtravio.Text = "Extravío";
            chkExtravio.UseVisualStyleBackColor = true;
            // 
            // chkAdeudoCubierto
            // 
            chkAdeudoCubierto.AutoSize = true;
            chkAdeudoCubierto.Font = new Font("Segoe UI", 9F);
            chkAdeudoCubierto.ForeColor = Color.FromArgb(70, 78, 84);
            chkAdeudoCubierto.Location = new Point(525, 50);
            chkAdeudoCubierto.Margin = new Padding(4, 4, 4, 4);
            chkAdeudoCubierto.Name = "chkAdeudoCubierto";
            chkAdeudoCubierto.Size = new Size(175, 29);
            chkAdeudoCubierto.TabIndex = 4;
            chkAdeudoCubierto.Text = "Adeudo Cubierto";
            chkAdeudoCubierto.UseVisualStyleBackColor = true;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Segoe UI", 9F);
            lblObservaciones.ForeColor = Color.FromArgb(70, 78, 84);
            lblObservaciones.Location = new Point(15, 98);
            lblObservaciones.Margin = new Padding(4, 0, 4, 0);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(128, 25);
            lblObservaciones.TabIndex = 5;
            lblObservaciones.Text = "Observaciones";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtObservaciones.Location = new Point(15, 122);
            txtObservaciones.Margin = new Padding(4, 4, 4, 4);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.ScrollBars = ScrollBars.Vertical;
            txtObservaciones.Size = new Size(1063, 72);
            txtObservaciones.TabIndex = 6;
            // 
            // panelBotones
            // 
            panelBotones.Controls.Add(btnRegistrar);
            panelBotones.Controls.Add(btnLimpiar);
            panelBotones.Dock = DockStyle.Fill;
            panelBotones.Location = new Point(0, 678);
            panelBotones.Margin = new Padding(0);
            panelBotones.Name = "panelBotones";
            panelBotones.Padding = new Padding(15, 10, 15, 10);
            panelBotones.Size = new Size(1125, 72);
            panelBotones.TabIndex = 3;
            panelBotones.WrapContents = false;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegistrar.Location = new Point(15, 10);
            btnRegistrar.Margin = new Padding(0, 0, 12, 0);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(231, 48);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar Devolución";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.Location = new Point(258, 10);
            btnLimpiar.Margin = new Padding(0);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(138, 48);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // ucDevoluciones
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            Controls.Add(layoutPrincipal);
            Margin = new Padding(4, 4, 4, 4);
            Name = "ucDevoluciones";
            Size = new Size(1125, 750);
            layoutPrincipal.ResumeLayout(false);
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            grpEjemplares.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEjemplares).EndInit();
            grpDetalles.ResumeLayout(false);
            grpDetalles.PerformLayout();
            panelBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutPrincipal;
        private GroupBox grpDatos;
        private Label lblFolio;
        private TextBox txtFolio;
        private Button btnBuscar;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblEstatus;
        private TextBox txtEstatus;
        private Label lblFechaPrestamo;
        private TextBox txtFechaPrestamo;
        private Label lblFechaLimite;
        private TextBox txtFechaLimite;
        private GroupBox grpEjemplares;
        private DataGridView dgvEjemplares;
        private DataGridViewCheckBoxColumn colEntregar;
        private DataGridViewTextBoxColumn colEjemplar;
        private DataGridViewTextBoxColumn colClave;
        private DataGridViewTextBoxColumn colMaterial;
        private DataGridViewTextBoxColumn colCosto;
        private GroupBox grpDetalles;
        private Label lblEstatusEntrega;
        private TextBox txtEstatusEntrega;
        private CheckBox chkDano;
        private CheckBox chkExtravio;
        private CheckBox chkAdeudoCubierto;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private FlowLayoutPanel panelBotones;
        private Button btnRegistrar;
        private Button btnLimpiar;
    }
}
