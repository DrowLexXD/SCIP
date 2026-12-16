namespace Gestordeprestamo
{
    partial class CatLaboratorio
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
            lblMenu = new Label();
            label1 = new Label();
            groupBox1 = new GroupBox();
            bt_Habilitar = new Button();
            bt_Registrar = new Button();
            bt_Modificar = new Button();
            tb_DescripcionLaboratorio = new TextBox();
            tb_NombreLaboratorio = new TextBox();
            tb_ClaveLaboratorio = new TextBox();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            label7 = new Label();
            dgv_Laboratorios = new DataGridView();
            bt_Salir = new Button();
            panelTop.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Laboratorios).BeginInit();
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
            panelTop.ForeColor = SystemColors.ActiveCaptionText;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(4);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1219, 74);
            panelTop.TabIndex = 2;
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
            lblUsuario.Location = new Point(2871, 20);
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
            btnCerrar.Location = new Point(3259, 18);
            btnCerrar.Margin = new Padding(4);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(119, 40);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar Sesión";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("MS UI Gothic", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMenu.Location = new Point(45, 110);
            lblMenu.Margin = new Padding(4, 0, 4, 0);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(330, 28);
            lblMenu.TabIndex = 3;
            lblMenu.Text = "Catálogo de Laboratorios";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(45, 154);
            label1.Name = "label1";
            label1.Size = new Size(571, 28);
            label1.TabIndex = 4;
            label1.Text = "Administra el conjunto de laboratorios asociados a la institución";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(bt_Habilitar);
            groupBox1.Controls.Add(bt_Registrar);
            groupBox1.Controls.Add(bt_Modificar);
            groupBox1.Controls.Add(tb_DescripcionLaboratorio);
            groupBox1.Controls.Add(tb_NombreLaboratorio);
            groupBox1.Controls.Add(tb_ClaveLaboratorio);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("MS UI Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(45, 185);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1138, 364);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos";
            // 
            // bt_Habilitar
            // 
            bt_Habilitar.Enabled = false;
            bt_Habilitar.ForeColor = SystemColors.ActiveCaptionText;
            bt_Habilitar.Location = new Point(624, 274);
            bt_Habilitar.Name = "bt_Habilitar";
            bt_Habilitar.Size = new Size(156, 52);
            bt_Habilitar.TabIndex = 12;
            bt_Habilitar.Text = "Habilitar";
            bt_Habilitar.UseVisualStyleBackColor = true;
            bt_Habilitar.Click += bt_Habilitar_Click;
            // 
            // bt_Registrar
            // 
            bt_Registrar.ForeColor = SystemColors.ActiveCaptionText;
            bt_Registrar.Location = new Point(948, 274);
            bt_Registrar.Name = "bt_Registrar";
            bt_Registrar.Size = new Size(156, 52);
            bt_Registrar.TabIndex = 11;
            bt_Registrar.Text = "Registrar";
            bt_Registrar.UseVisualStyleBackColor = true;
            bt_Registrar.Click += bt_Registrar_Click;
            // 
            // bt_Modificar
            // 
            bt_Modificar.Enabled = false;
            bt_Modificar.ForeColor = SystemColors.ActiveCaptionText;
            bt_Modificar.Location = new Point(786, 274);
            bt_Modificar.Name = "bt_Modificar";
            bt_Modificar.Size = new Size(156, 52);
            bt_Modificar.TabIndex = 10;
            bt_Modificar.Text = "Modificar";
            bt_Modificar.UseVisualStyleBackColor = true;
            bt_Modificar.Click += bt_Modificar_Click;
            // 
            // tb_DescripcionLaboratorio
            // 
            tb_DescripcionLaboratorio.Font = new Font("Segoe UI", 10F);
            tb_DescripcionLaboratorio.Location = new Point(746, 66);
            tb_DescripcionLaboratorio.Multiline = true;
            tb_DescripcionLaboratorio.Name = "tb_DescripcionLaboratorio";
            tb_DescripcionLaboratorio.Size = new Size(358, 169);
            tb_DescripcionLaboratorio.TabIndex = 8;
            // 
            // tb_NombreLaboratorio
            // 
            tb_NombreLaboratorio.Font = new Font("Segoe UI", 10F);
            tb_NombreLaboratorio.Location = new Point(163, 170);
            tb_NombreLaboratorio.Name = "tb_NombreLaboratorio";
            tb_NombreLaboratorio.Size = new Size(358, 34);
            tb_NombreLaboratorio.TabIndex = 6;
            // 
            // tb_ClaveLaboratorio
            // 
            tb_ClaveLaboratorio.Font = new Font("Segoe UI", 10F);
            tb_ClaveLaboratorio.Location = new Point(163, 66);
            tb_ClaveLaboratorio.Name = "tb_ClaveLaboratorio";
            tb_ClaveLaboratorio.Size = new Size(358, 34);
            tb_ClaveLaboratorio.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(576, 69);
            label5.Name = "label5";
            label5.Size = new Size(152, 24);
            label5.TabIndex = 3;
            label5.Text = "Descripción: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 173);
            label3.Name = "label3";
            label3.Size = new Size(99, 24);
            label3.TabIndex = 1;
            label3.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 69);
            label2.Name = "label2";
            label2.Size = new Size(76, 24);
            label2.TabIndex = 0;
            label2.Text = "Clave:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(45, 570);
            label7.Name = "label7";
            label7.Size = new Size(1069, 28);
            label7.TabIndex = 7;
            label7.Text = "Selecciona un registro para cargar sus datos. Edita, da de baja o habilita el registro con los comandos de la parte superior.";
            // 
            // dgv_Laboratorios
            // 
            dgv_Laboratorios.BackgroundColor = Color.PowderBlue;
            dgv_Laboratorios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Laboratorios.Location = new Point(45, 632);
            dgv_Laboratorios.Name = "dgv_Laboratorios";
            dgv_Laboratorios.RowHeadersWidth = 62;
            dgv_Laboratorios.Size = new Size(1138, 322);
            dgv_Laboratorios.TabIndex = 8;
            dgv_Laboratorios.DoubleClick += dgv_Laboratorios_DoubleClick;
            // 
            // bt_Salir
            // 
            bt_Salir.Font = new Font("MS UI Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bt_Salir.ForeColor = SystemColors.ActiveCaptionText;
            bt_Salir.Location = new Point(993, 977);
            bt_Salir.Name = "bt_Salir";
            bt_Salir.Size = new Size(156, 52);
            bt_Salir.TabIndex = 13;
            bt_Salir.Text = "SALIR";
            bt_Salir.UseVisualStyleBackColor = true;
            bt_Salir.Click += bt_Salir_Click;
            // 
            // CatLaboratorio
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(44, 68, 80);
            ClientSize = new Size(1219, 1050);
            Controls.Add(bt_Salir);
            Controls.Add(dgv_Laboratorios);
            Controls.Add(label7);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(lblMenu);
            Controls.Add(panelTop);
            ForeColor = SystemColors.ButtonHighlight;
            Name = "CatLaboratorio";
            Text = "CatLaboratorio";
            Load += CatLaboratorio_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Laboratorios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTop;
        private Label lblLogo;
        private Label lblUsuario;
        private Button btnCerrar;
        private Label lblMenu;
        private Label label1;
        private GroupBox groupBox1;
        private Button bt_Registrar;
        private Button bt_Modificar;
        private TextBox tb_DescripcionLaboratorio;
        private TextBox tb_NombreLaboratorio;
        private TextBox tb_ClaveLaboratorio;
        private Label label5;
        private Label label3;
        private Label label2;
        private Button bt_Habilitar;
        private Label label7;
        private DataGridView dgv_Laboratorios;
        private Button bt_Salir;
    }
}