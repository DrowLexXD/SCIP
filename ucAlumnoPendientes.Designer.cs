using System.Drawing;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    partial class ucAlumnoPendientes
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
            panelHeader = new Panel();
            lblTitulo = new Label();
            lblMatricula = new Label();
            txtMatricula = new TextBox();
            btnConsultar = new Button();
            dgvPendientes = new DataGridView();
            colFolio = new DataGridViewTextBoxColumn();
            colEjemplar = new DataGridViewTextBoxColumn();
            colClave = new DataGridViewTextBoxColumn();
            colMaterial = new DataGridViewTextBoxColumn();
            colLaboratorio = new DataGridViewTextBoxColumn();
            colFechaLimite = new DataGridViewTextBoxColumn();
            colEstatus = new DataGridViewTextBoxColumn();
            colAdeudo = new DataGridViewTextBoxColumn();
            lblMensaje = new Label();
            layoutPrincipal.SuspendLayout();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPendientes).BeginInit();
            SuspendLayout();
            // 
            // layoutPrincipal
            // 
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(panelHeader, 0, 0);
            layoutPrincipal.Controls.Add(dgvPendientes, 0, 1);
            layoutPrincipal.Controls.Add(lblMensaje, 0, 2);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Location = new Point(0, 0);
            layoutPrincipal.Margin = new Padding(0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.RowCount = 3;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutPrincipal.Size = new Size(900, 600);
            layoutPrincipal.TabIndex = 0;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Controls.Add(lblMatricula);
            panelHeader.Controls.Add(txtMatricula);
            panelHeader.Controls.Add(btnConsultar);
            panelHeader.Dock = DockStyle.Fill;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(900, 70);
            panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(18, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(340, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Materiales pendientes por entregar";
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(20, 43);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(73, 20);
            lblMatricula.TabIndex = 1;
            lblMatricula.Text = "Matrícula";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(99, 40);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.ReadOnly = true;
            txtMatricula.Size = new Size(160, 27);
            txtMatricula.TabIndex = 2;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(275, 38);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(110, 30);
            btnConsultar.TabIndex = 3;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            // 
            // dgvPendientes
            // 
            dgvPendientes.AllowUserToAddRows = false;
            dgvPendientes.AllowUserToDeleteRows = false;
            dgvPendientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPendientes.BackgroundColor = Color.White;
            dgvPendientes.BorderStyle = BorderStyle.FixedSingle;
            dgvPendientes.ColumnHeadersHeight = 32;
            dgvPendientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPendientes.Columns.AddRange(new DataGridViewColumn[] { colFolio, colEjemplar, colClave, colMaterial, colLaboratorio, colFechaLimite, colEstatus, colAdeudo });
            dgvPendientes.Dock = DockStyle.Fill;
            dgvPendientes.Location = new Point(10, 78);
            dgvPendientes.Margin = new Padding(10, 8, 10, 4);
            dgvPendientes.MultiSelect = false;
            dgvPendientes.Name = "dgvPendientes";
            dgvPendientes.ReadOnly = true;
            dgvPendientes.RowHeadersVisible = false;
            dgvPendientes.RowHeadersWidth = 51;
            dgvPendientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPendientes.Size = new Size(880, 470);
            dgvPendientes.TabIndex = 1;
            // 
            // colFolio
            // 
            colFolio.FillWeight = 12F;
            colFolio.HeaderText = "Folio";
            colFolio.MinimumWidth = 6;
            colFolio.Name = "colFolio";
            colFolio.ReadOnly = true;
            // 
            // colEjemplar
            // 
            colEjemplar.FillWeight = 12F;
            colEjemplar.HeaderText = "Ejemplar";
            colEjemplar.MinimumWidth = 6;
            colEjemplar.Name = "colEjemplar";
            colEjemplar.ReadOnly = true;
            // 
            // colClave
            // 
            colClave.FillWeight = 12F;
            colClave.HeaderText = "Clave";
            colClave.MinimumWidth = 6;
            colClave.Name = "colClave";
            colClave.ReadOnly = true;
            // 
            // colMaterial
            // 
            colMaterial.FillWeight = 26F;
            colMaterial.HeaderText = "Material";
            colMaterial.MinimumWidth = 6;
            colMaterial.Name = "colMaterial";
            colMaterial.ReadOnly = true;
            // 
            // colLaboratorio
            // 
            colLaboratorio.FillWeight = 14F;
            colLaboratorio.HeaderText = "Laboratorio";
            colLaboratorio.MinimumWidth = 6;
            colLaboratorio.Name = "colLaboratorio";
            colLaboratorio.ReadOnly = true;
            // 
            // colFechaLimite
            // 
            colFechaLimite.FillWeight = 12F;
            colFechaLimite.HeaderText = "Fecha Límite";
            colFechaLimite.MinimumWidth = 6;
            colFechaLimite.Name = "colFechaLimite";
            colFechaLimite.ReadOnly = true;
            // 
            // colEstatus
            // 
            colEstatus.FillWeight = 14F;
            colEstatus.HeaderText = "Estatus";
            colEstatus.MinimumWidth = 6;
            colEstatus.Name = "colEstatus";
            colEstatus.ReadOnly = true;
            // 
            // colAdeudo
            // 
            colAdeudo.FillWeight = 12F;
            colAdeudo.HeaderText = "Adeudo";
            colAdeudo.MinimumWidth = 6;
            colAdeudo.Name = "colAdeudo";
            colAdeudo.ReadOnly = true;
            // 
            // lblMensaje
            // 
            lblMensaje.Dock = DockStyle.Fill;
            lblMensaje.Font = new Font("Segoe UI", 9F);
            lblMensaje.Location = new Point(12, 560);
            lblMensaje.Margin = new Padding(12, 4, 12, 8);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(876, 32);
            lblMensaje.TabIndex = 2;
            lblMensaje.Text = "Sin consultar.";
            lblMensaje.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ucAlumnoPendientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            Controls.Add(layoutPrincipal);
            Name = "ucAlumnoPendientes";
            Size = new Size(900, 600);
            layoutPrincipal.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPendientes).EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutPrincipal;
        private Panel panelHeader;
        private Label lblTitulo;
        private Label lblMatricula;
        private TextBox txtMatricula;
        private Button btnConsultar;
        private DataGridView dgvPendientes;
        private DataGridViewTextBoxColumn colFolio;
        private DataGridViewTextBoxColumn colEjemplar;
        private DataGridViewTextBoxColumn colClave;
        private DataGridViewTextBoxColumn colMaterial;
        private DataGridViewTextBoxColumn colLaboratorio;
        private DataGridViewTextBoxColumn colFechaLimite;
        private DataGridViewTextBoxColumn colEstatus;
        private DataGridViewTextBoxColumn colAdeudo;
        private Label lblMensaje;
    }
}
