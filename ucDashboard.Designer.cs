using System.Drawing;
using System.Windows.Forms;

namespace Gestordeprestamo
{
    partial class ucDashboard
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
            lblSubtitulo = new Label();
            cmbLaboratorio = new ComboBox();
            btnActualizar = new Button();
            lblActualizado = new Label();
            cardsTable = new TableLayoutPanel();
            cardActivos = new TableLayoutPanel();
            lblTituloActivos = new Label();
            lblValorActivos = new Label();
            cardAtrasos = new TableLayoutPanel();
            lblTituloAtrasos = new Label();
            lblValorAtrasos = new Label();
            cardBajas = new TableLayoutPanel();
            lblTituloBajas = new Label();
            lblValorBajas = new Label();
            cardPrestados = new TableLayoutPanel();
            lblTituloPrestados = new Label();
            lblValorPrestados = new Label();
            panelTablas = new TableLayoutPanel();
            grpAtrasos = new GroupBox();
            dgvAtrasos = new DataGridView();
            colMatricula = new DataGridViewTextBoxColumn();
            colAlumno = new DataGridViewTextBoxColumn();
            colDias = new DataGridViewTextBoxColumn();
            grpExistencias = new GroupBox();
            dgvExistencias = new DataGridView();
            colLaboratorio = new DataGridViewTextBoxColumn();
            colDisponibles = new DataGridViewTextBoxColumn();
            colPrestados = new DataGridViewTextBoxColumn();
            layoutPrincipal.SuspendLayout();
            panelHeader.SuspendLayout();
            cardsTable.SuspendLayout();
            cardActivos.SuspendLayout();
            cardAtrasos.SuspendLayout();
            cardBajas.SuspendLayout();
            cardPrestados.SuspendLayout();
            panelTablas.SuspendLayout();
            grpAtrasos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAtrasos).BeginInit();
            grpExistencias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExistencias).BeginInit();
            SuspendLayout();
            // 
            // layoutPrincipal
            // 
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(panelHeader, 0, 0);
            layoutPrincipal.Controls.Add(cardsTable, 0, 1);
            layoutPrincipal.Controls.Add(panelTablas, 0, 2);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Location = new Point(0, 0);
            layoutPrincipal.Margin = new Padding(0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.RowCount = 3;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.Size = new Size(900, 600);
            layoutPrincipal.TabIndex = 0;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Controls.Add(lblSubtitulo);
            panelHeader.Controls.Add(cmbLaboratorio);
            panelHeader.Controls.Add(btnActualizar);
            panelHeader.Controls.Add(lblActualizado);
            panelHeader.Dock = DockStyle.Fill;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(900, 66);
            panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitulo.Location = new Point(18, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(294, 35);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Dashboard de operaciones";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(110, 118, 126);
            lblSubtitulo.Location = new Point(21, 42);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(309, 20);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Resumen real de préstamos, atrasos y existencias";
            // 
            // cmbLaboratorio
            // 
            cmbLaboratorio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbLaboratorio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLaboratorio.FormattingEnabled = true;
            cmbLaboratorio.Location = new Point(556, 18);
            cmbLaboratorio.Name = "cmbLaboratorio";
            cmbLaboratorio.Size = new Size(180, 28);
            cmbLaboratorio.TabIndex = 2;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnActualizar.Location = new Point(746, 16);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(136, 32);
            btnActualizar.TabIndex = 3;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // lblActualizado
            // 
            lblActualizado.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblActualizado.Font = new Font("Segoe UI", 8F);
            lblActualizado.ForeColor = Color.FromArgb(110, 118, 126);
            lblActualizado.Location = new Point(556, 48);
            lblActualizado.Name = "lblActualizado";
            lblActualizado.Size = new Size(326, 18);
            lblActualizado.TabIndex = 4;
            lblActualizado.Text = "Actualizado: --:--:--";
            lblActualizado.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cardsTable
            // 
            cardsTable.ColumnCount = 4;
            cardsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsTable.Controls.Add(cardActivos, 0, 0);
            cardsTable.Controls.Add(cardAtrasos, 1, 0);
            cardsTable.Controls.Add(cardBajas, 2, 0);
            cardsTable.Controls.Add(cardPrestados, 3, 0);
            cardsTable.Dock = DockStyle.Fill;
            cardsTable.Location = new Point(0, 66);
            cardsTable.Margin = new Padding(0);
            cardsTable.Name = "cardsTable";
            cardsTable.Padding = new Padding(10, 6, 10, 6);
            cardsTable.RowCount = 1;
            cardsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardsTable.Size = new Size(900, 110);
            cardsTable.TabIndex = 1;
            // 
            // cardActivos
            // 
            cardActivos.BackColor = Color.White;
            cardActivos.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            cardActivos.ColumnCount = 1;
            cardActivos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardActivos.Controls.Add(lblTituloActivos, 0, 0);
            cardActivos.Controls.Add(lblValorActivos, 0, 1);
            cardActivos.Dock = DockStyle.Fill;
            cardActivos.Location = new Point(16, 12);
            cardActivos.Margin = new Padding(6);
            cardActivos.Name = "cardActivos";
            cardActivos.RowCount = 2;
            cardActivos.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            cardActivos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardActivos.Size = new Size(203, 86);
            cardActivos.TabIndex = 0;
            // 
            // lblTituloActivos
            // 
            lblTituloActivos.Dock = DockStyle.Fill;
            lblTituloActivos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloActivos.ForeColor = Color.FromArgb(90, 98, 104);
            lblTituloActivos.Location = new Point(1, 1);
            lblTituloActivos.Name = "lblTituloActivos";
            lblTituloActivos.Size = new Size(201, 26);
            lblTituloActivos.TabIndex = 0;
            lblTituloActivos.Text = "PRÉSTAMOS ACTIVOS";
            lblTituloActivos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblValorActivos
            // 
            lblValorActivos.Dock = DockStyle.Fill;
            lblValorActivos.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblValorActivos.ForeColor = Color.FromArgb(41, 128, 185);
            lblValorActivos.Location = new Point(1, 28);
            lblValorActivos.Name = "lblValorActivos";
            lblValorActivos.Size = new Size(201, 57);
            lblValorActivos.TabIndex = 1;
            lblValorActivos.Text = "0";
            lblValorActivos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardAtrasos
            // 
            cardAtrasos.BackColor = Color.White;
            cardAtrasos.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            cardAtrasos.ColumnCount = 1;
            cardAtrasos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardAtrasos.Controls.Add(lblTituloAtrasos, 0, 0);
            cardAtrasos.Controls.Add(lblValorAtrasos, 0, 1);
            cardAtrasos.Dock = DockStyle.Fill;
            cardAtrasos.Location = new Point(231, 12);
            cardAtrasos.Margin = new Padding(6);
            cardAtrasos.Name = "cardAtrasos";
            cardAtrasos.RowCount = 2;
            cardAtrasos.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            cardAtrasos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardAtrasos.Size = new Size(203, 86);
            cardAtrasos.TabIndex = 1;
            // 
            // lblTituloAtrasos
            // 
            lblTituloAtrasos.Dock = DockStyle.Fill;
            lblTituloAtrasos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloAtrasos.ForeColor = Color.FromArgb(90, 98, 104);
            lblTituloAtrasos.Location = new Point(1, 1);
            lblTituloAtrasos.Name = "lblTituloAtrasos";
            lblTituloAtrasos.Size = new Size(201, 26);
            lblTituloAtrasos.TabIndex = 0;
            lblTituloAtrasos.Text = "ALUMNOS CON ATRASO > 3";
            lblTituloAtrasos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblValorAtrasos
            // 
            lblValorAtrasos.Dock = DockStyle.Fill;
            lblValorAtrasos.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblValorAtrasos.ForeColor = Color.FromArgb(192, 57, 43);
            lblValorAtrasos.Location = new Point(1, 28);
            lblValorAtrasos.Name = "lblValorAtrasos";
            lblValorAtrasos.Size = new Size(201, 57);
            lblValorAtrasos.TabIndex = 1;
            lblValorAtrasos.Text = "0";
            lblValorAtrasos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardBajas
            // 
            cardBajas.BackColor = Color.White;
            cardBajas.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            cardBajas.ColumnCount = 1;
            cardBajas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardBajas.Controls.Add(lblTituloBajas, 0, 0);
            cardBajas.Controls.Add(lblValorBajas, 0, 1);
            cardBajas.Dock = DockStyle.Fill;
            cardBajas.Location = new Point(446, 12);
            cardBajas.Margin = new Padding(6);
            cardBajas.Name = "cardBajas";
            cardBajas.RowCount = 2;
            cardBajas.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            cardBajas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardBajas.Size = new Size(203, 86);
            cardBajas.TabIndex = 2;
            // 
            // lblTituloBajas
            // 
            lblTituloBajas.Dock = DockStyle.Fill;
            lblTituloBajas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloBajas.ForeColor = Color.FromArgb(90, 98, 104);
            lblTituloBajas.Location = new Point(1, 1);
            lblTituloBajas.Name = "lblTituloBajas";
            lblTituloBajas.Size = new Size(201, 26);
            lblTituloBajas.TabIndex = 0;
            lblTituloBajas.Text = "MATERIALES EN BAJA";
            lblTituloBajas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblValorBajas
            // 
            lblValorBajas.Dock = DockStyle.Fill;
            lblValorBajas.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblValorBajas.ForeColor = Color.FromArgb(127, 140, 141);
            lblValorBajas.Location = new Point(1, 28);
            lblValorBajas.Name = "lblValorBajas";
            lblValorBajas.Size = new Size(201, 57);
            lblValorBajas.TabIndex = 1;
            lblValorBajas.Text = "0";
            lblValorBajas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardPrestados
            // 
            cardPrestados.BackColor = Color.White;
            cardPrestados.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            cardPrestados.ColumnCount = 1;
            cardPrestados.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardPrestados.Controls.Add(lblTituloPrestados, 0, 0);
            cardPrestados.Controls.Add(lblValorPrestados, 0, 1);
            cardPrestados.Dock = DockStyle.Fill;
            cardPrestados.Location = new Point(661, 12);
            cardPrestados.Margin = new Padding(6);
            cardPrestados.Name = "cardPrestados";
            cardPrestados.RowCount = 2;
            cardPrestados.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            cardPrestados.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardPrestados.Size = new Size(203, 86);
            cardPrestados.TabIndex = 3;
            // 
            // lblTituloPrestados
            // 
            lblTituloPrestados.Dock = DockStyle.Fill;
            lblTituloPrestados.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloPrestados.ForeColor = Color.FromArgb(90, 98, 104);
            lblTituloPrestados.Location = new Point(1, 1);
            lblTituloPrestados.Name = "lblTituloPrestados";
            lblTituloPrestados.Size = new Size(201, 26);
            lblTituloPrestados.TabIndex = 0;
            lblTituloPrestados.Text = "EJEMPLARES PRESTADOS";
            lblTituloPrestados.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblValorPrestados
            // 
            lblValorPrestados.Dock = DockStyle.Fill;
            lblValorPrestados.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblValorPrestados.ForeColor = Color.FromArgb(39, 174, 96);
            lblValorPrestados.Location = new Point(1, 28);
            lblValorPrestados.Name = "lblValorPrestados";
            lblValorPrestados.Size = new Size(201, 57);
            lblValorPrestados.TabIndex = 1;
            lblValorPrestados.Text = "0";
            lblValorPrestados.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelTablas
            // 
            panelTablas.ColumnCount = 2;
            panelTablas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelTablas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelTablas.Controls.Add(grpAtrasos, 0, 0);
            panelTablas.Controls.Add(grpExistencias, 1, 0);
            panelTablas.Dock = DockStyle.Fill;
            panelTablas.Location = new Point(0, 176);
            panelTablas.Margin = new Padding(0);
            panelTablas.Name = "panelTablas";
            panelTablas.Padding = new Padding(10, 6, 10, 10);
            panelTablas.RowCount = 1;
            panelTablas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelTablas.Size = new Size(900, 424);
            panelTablas.TabIndex = 2;
            // 
            // grpAtrasos
            // 
            grpAtrasos.Controls.Add(dgvAtrasos);
            grpAtrasos.Dock = DockStyle.Fill;
            grpAtrasos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpAtrasos.ForeColor = Color.FromArgb(44, 62, 80);
            grpAtrasos.Location = new Point(16, 12);
            grpAtrasos.Margin = new Padding(6);
            grpAtrasos.Name = "grpAtrasos";
            grpAtrasos.Padding = new Padding(8);
            grpAtrasos.Size = new Size(428, 396);
            grpAtrasos.TabIndex = 0;
            grpAtrasos.TabStop = false;
            grpAtrasos.Text = "Alumnos con Atraso > 3";
            // 
            // dgvAtrasos
            // 
            dgvAtrasos.AllowUserToAddRows = false;
            dgvAtrasos.AllowUserToDeleteRows = false;
            dgvAtrasos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAtrasos.BackgroundColor = Color.White;
            dgvAtrasos.BorderStyle = BorderStyle.None;
            dgvAtrasos.ColumnHeadersHeight = 32;
            dgvAtrasos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAtrasos.Columns.AddRange(new DataGridViewColumn[] { colMatricula, colAlumno, colDias });
            dgvAtrasos.Dock = DockStyle.Fill;
            dgvAtrasos.EnableHeadersVisualStyles = false;
            dgvAtrasos.Location = new Point(8, 28);
            dgvAtrasos.MultiSelect = false;
            dgvAtrasos.Name = "dgvAtrasos";
            dgvAtrasos.ReadOnly = true;
            dgvAtrasos.RowHeadersVisible = false;
            dgvAtrasos.RowHeadersWidth = 51;
            dgvAtrasos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAtrasos.Size = new Size(412, 360);
            dgvAtrasos.TabIndex = 0;
            // 
            // colMatricula
            // 
            colMatricula.FillWeight = 35F;
            colMatricula.HeaderText = "Matrícula";
            colMatricula.MinimumWidth = 6;
            colMatricula.Name = "colMatricula";
            colMatricula.ReadOnly = true;
            // 
            // colAlumno
            // 
            colAlumno.FillWeight = 50F;
            colAlumno.HeaderText = "Alumno";
            colAlumno.MinimumWidth = 6;
            colAlumno.Name = "colAlumno";
            colAlumno.ReadOnly = true;
            // 
            // colDias
            // 
            colDias.FillWeight = 15F;
            colDias.HeaderText = "Días";
            colDias.MinimumWidth = 6;
            colDias.Name = "colDias";
            colDias.ReadOnly = true;
            // 
            // grpExistencias
            // 
            grpExistencias.Controls.Add(dgvExistencias);
            grpExistencias.Dock = DockStyle.Fill;
            grpExistencias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpExistencias.ForeColor = Color.FromArgb(44, 62, 80);
            grpExistencias.Location = new Point(456, 12);
            grpExistencias.Margin = new Padding(6);
            grpExistencias.Name = "grpExistencias";
            grpExistencias.Padding = new Padding(8);
            grpExistencias.Size = new Size(428, 396);
            grpExistencias.TabIndex = 1;
            grpExistencias.TabStop = false;
            grpExistencias.Text = "Existencias por Laboratorio";
            // 
            // dgvExistencias
            // 
            dgvExistencias.AllowUserToAddRows = false;
            dgvExistencias.AllowUserToDeleteRows = false;
            dgvExistencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExistencias.BackgroundColor = Color.White;
            dgvExistencias.BorderStyle = BorderStyle.None;
            dgvExistencias.ColumnHeadersHeight = 32;
            dgvExistencias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvExistencias.Columns.AddRange(new DataGridViewColumn[] { colLaboratorio, colDisponibles, colPrestados });
            dgvExistencias.Dock = DockStyle.Fill;
            dgvExistencias.EnableHeadersVisualStyles = false;
            dgvExistencias.Location = new Point(8, 28);
            dgvExistencias.MultiSelect = false;
            dgvExistencias.Name = "dgvExistencias";
            dgvExistencias.ReadOnly = true;
            dgvExistencias.RowHeadersVisible = false;
            dgvExistencias.RowHeadersWidth = 51;
            dgvExistencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExistencias.Size = new Size(412, 360);
            dgvExistencias.TabIndex = 0;
            // 
            // colLaboratorio
            // 
            colLaboratorio.FillWeight = 50F;
            colLaboratorio.HeaderText = "Laboratorio";
            colLaboratorio.MinimumWidth = 6;
            colLaboratorio.Name = "colLaboratorio";
            colLaboratorio.ReadOnly = true;
            // 
            // colDisponibles
            // 
            colDisponibles.FillWeight = 25F;
            colDisponibles.HeaderText = "Disp.";
            colDisponibles.MinimumWidth = 6;
            colDisponibles.Name = "colDisponibles";
            colDisponibles.ReadOnly = true;
            // 
            // colPrestados
            // 
            colPrestados.FillWeight = 25F;
            colPrestados.HeaderText = "Prest.";
            colPrestados.MinimumWidth = 6;
            colPrestados.Name = "colPrestados";
            colPrestados.ReadOnly = true;
            // 
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            Controls.Add(layoutPrincipal);
            Name = "ucDashboard";
            Size = new Size(900, 600);
            layoutPrincipal.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            cardsTable.ResumeLayout(false);
            cardActivos.ResumeLayout(false);
            cardAtrasos.ResumeLayout(false);
            cardBajas.ResumeLayout(false);
            cardPrestados.ResumeLayout(false);
            panelTablas.ResumeLayout(false);
            grpAtrasos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAtrasos).EndInit();
            grpExistencias.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvExistencias).EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutPrincipal;
        private Panel panelHeader;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private ComboBox cmbLaboratorio;
        private Button btnActualizar;
        private Label lblActualizado;
        private TableLayoutPanel cardsTable;
        private TableLayoutPanel cardActivos;
        private Label lblTituloActivos;
        private Label lblValorActivos;
        private TableLayoutPanel cardAtrasos;
        private Label lblTituloAtrasos;
        private Label lblValorAtrasos;
        private TableLayoutPanel cardBajas;
        private Label lblTituloBajas;
        private Label lblValorBajas;
        private TableLayoutPanel cardPrestados;
        private Label lblTituloPrestados;
        private Label lblValorPrestados;
        private TableLayoutPanel panelTablas;
        private GroupBox grpAtrasos;
        private DataGridView dgvAtrasos;
        private DataGridViewTextBoxColumn colMatricula;
        private DataGridViewTextBoxColumn colAlumno;
        private DataGridViewTextBoxColumn colDias;
        private GroupBox grpExistencias;
        private DataGridView dgvExistencias;
        private DataGridViewTextBoxColumn colLaboratorio;
        private DataGridViewTextBoxColumn colDisponibles;
        private DataGridViewTextBoxColumn colPrestados;
    }
}
