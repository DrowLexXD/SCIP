namespace Gestordeprestamo
{
    partial class CatLaboratorista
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
            cb_IDLaboratorista = new ComboBox();
            cb_IDUsuario = new ComboBox();
            label7 = new Label();
            bt_Habilitar = new Button();
            bt_Registrar = new Button();
            bt_Modificar = new Button();
            tb_Turno = new TextBox();
            tb_NumEmpleado = new TextBox();
            tb_NombreLaboratorista = new TextBox();
            tb_CorreoLaboratorista = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label8 = new Label();
            dgv_Laboratoristas = new DataGridView();
            bt_Salir = new Button();
            panelTop.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Laboratoristas).BeginInit();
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
            panelTop.Size = new Size(1207, 74);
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
            lblUsuario.Location = new Point(2859, 20);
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
            btnCerrar.Location = new Point(3247, 18);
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
            lblMenu.Location = new Point(43, 119);
            lblMenu.Margin = new Padding(4, 0, 4, 0);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(354, 28);
            lblMenu.TabIndex = 3;
            lblMenu.Text = "Catálogo de Laboratoristas";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(43, 162);
            label1.Name = "label1";
            label1.Size = new Size(707, 28);
            label1.TabIndex = 4;
            label1.Text = "Administra compendio de laboratoristas asociados que laboran en la institución";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cb_IDLaboratorista);
            groupBox1.Controls.Add(cb_IDUsuario);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(bt_Habilitar);
            groupBox1.Controls.Add(bt_Registrar);
            groupBox1.Controls.Add(bt_Modificar);
            groupBox1.Controls.Add(tb_Turno);
            groupBox1.Controls.Add(tb_NumEmpleado);
            groupBox1.Controls.Add(tb_NombreLaboratorista);
            groupBox1.Controls.Add(tb_CorreoLaboratorista);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("MS UI Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(43, 212);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1138, 402);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos";
            // 
            // cb_IDLaboratorista
            // 
            cb_IDLaboratorista.FormattingEnabled = true;
            cb_IDLaboratorista.Location = new Point(746, 265);
            cb_IDLaboratorista.Name = "cb_IDLaboratorista";
            cb_IDLaboratorista.Size = new Size(358, 32);
            cb_IDLaboratorista.TabIndex = 15;
            // 
            // cb_IDUsuario
            // 
            cb_IDUsuario.FormattingEnabled = true;
            cb_IDUsuario.Location = new Point(746, 167);
            cb_IDUsuario.Name = "cb_IDUsuario";
            cb_IDUsuario.Size = new Size(358, 32);
            cb_IDUsuario.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(591, 170);
            label7.Name = "label7";
            label7.Size = new Size(137, 24);
            label7.TabIndex = 13;
            label7.Text = "ID Usuario: ";
            // 
            // bt_Habilitar
            // 
            bt_Habilitar.Enabled = false;
            bt_Habilitar.ForeColor = SystemColors.ActiveCaptionText;
            bt_Habilitar.Location = new Point(624, 326);
            bt_Habilitar.Name = "bt_Habilitar";
            bt_Habilitar.Size = new Size(156, 52);
            bt_Habilitar.TabIndex = 12;
            bt_Habilitar.Text = "Habilitar";
            bt_Habilitar.UseVisualStyleBackColor = true;
            // 
            // bt_Registrar
            // 
            bt_Registrar.ForeColor = SystemColors.ActiveCaptionText;
            bt_Registrar.Location = new Point(948, 326);
            bt_Registrar.Name = "bt_Registrar";
            bt_Registrar.Size = new Size(156, 52);
            bt_Registrar.TabIndex = 11;
            bt_Registrar.Text = "Registrar";
            bt_Registrar.UseVisualStyleBackColor = true;
            // 
            // bt_Modificar
            // 
            bt_Modificar.Enabled = false;
            bt_Modificar.ForeColor = SystemColors.ActiveCaptionText;
            bt_Modificar.Location = new Point(786, 326);
            bt_Modificar.Name = "bt_Modificar";
            bt_Modificar.Size = new Size(156, 52);
            bt_Modificar.TabIndex = 10;
            bt_Modificar.Text = "Modificar";
            bt_Modificar.UseVisualStyleBackColor = true;
            // 
            // tb_Turno
            // 
            tb_Turno.Font = new Font("Segoe UI", 10F);
            tb_Turno.Location = new Point(746, 66);
            tb_Turno.Name = "tb_Turno";
            tb_Turno.Size = new Size(358, 34);
            tb_Turno.TabIndex = 8;
            // 
            // tb_NumEmpleado
            // 
            tb_NumEmpleado.Font = new Font("Segoe UI", 10F);
            tb_NumEmpleado.Location = new Point(230, 69);
            tb_NumEmpleado.Name = "tb_NumEmpleado";
            tb_NumEmpleado.Size = new Size(291, 34);
            tb_NumEmpleado.TabIndex = 7;
            // 
            // tb_NombreLaboratorista
            // 
            tb_NombreLaboratorista.Font = new Font("Segoe UI", 10F);
            tb_NombreLaboratorista.Location = new Point(163, 170);
            tb_NombreLaboratorista.Name = "tb_NombreLaboratorista";
            tb_NombreLaboratorista.Size = new Size(358, 34);
            tb_NombreLaboratorista.TabIndex = 6;
            // 
            // tb_CorreoLaboratorista
            // 
            tb_CorreoLaboratorista.Font = new Font("Segoe UI", 10F);
            tb_CorreoLaboratorista.Location = new Point(163, 263);
            tb_CorreoLaboratorista.Name = "tb_CorreoLaboratorista";
            tb_CorreoLaboratorista.Size = new Size(358, 34);
            tb_CorreoLaboratorista.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(549, 268);
            label6.Name = "label6";
            label6.Size = new Size(179, 24);
            label6.TabIndex = 4;
            label6.Text = "ID Laboratorio: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(641, 76);
            label5.Name = "label5";
            label5.Size = new Size(87, 24);
            label5.TabIndex = 3;
            label5.Text = "Turno: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(42, 268);
            label4.Name = "label4";
            label4.Size = new Size(90, 24);
            label4.TabIndex = 2;
            label4.Text = "Correo:";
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
            label2.Size = new Size(182, 24);
            label2.TabIndex = 0;
            label2.Text = "Num. Empleado:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(43, 642);
            label8.Name = "label8";
            label8.Size = new Size(1069, 28);
            label8.TabIndex = 7;
            label8.Text = "Selecciona un registro para cargar sus datos. Edita, da de baja o habilita el registro con los comandos de la parte superior.";
            // 
            // dgv_Laboratoristas
            // 
            dgv_Laboratoristas.BackgroundColor = Color.PowderBlue;
            dgv_Laboratoristas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Laboratoristas.Location = new Point(43, 689);
            dgv_Laboratoristas.Name = "dgv_Laboratoristas";
            dgv_Laboratoristas.RowHeadersWidth = 62;
            dgv_Laboratoristas.Size = new Size(1138, 258);
            dgv_Laboratoristas.TabIndex = 9;
            // 
            // bt_Salir
            // 
            bt_Salir.Font = new Font("MS UI Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bt_Salir.ForeColor = SystemColors.ActiveCaptionText;
            bt_Salir.Location = new Point(991, 971);
            bt_Salir.Name = "bt_Salir";
            bt_Salir.Size = new Size(156, 52);
            bt_Salir.TabIndex = 13;
            bt_Salir.Text = "SALIR";
            bt_Salir.UseVisualStyleBackColor = true;
            // 
            // CatLaboratorista
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(44, 68, 80);
            ClientSize = new Size(1207, 1050);
            Controls.Add(bt_Salir);
            Controls.Add(dgv_Laboratoristas);
            Controls.Add(label8);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(lblMenu);
            Controls.Add(panelTop);
            ForeColor = SystemColors.ButtonHighlight;
            Name = "CatLaboratorista";
            Text = "CatLaboratorista";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Laboratoristas).EndInit();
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
        private Button bt_Habilitar;
        private Button bt_Registrar;
        private Button bt_Modificar;
        private TextBox tb_Turno;
        private TextBox tb_NumEmpleado;
        private TextBox tb_NombreLaboratorista;
        private TextBox tb_CorreoLaboratorista;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label7;
        private ComboBox cb_IDLaboratorista;
        private ComboBox cb_IDUsuario;
        private Label label8;
        private DataGridView dgv_Laboratoristas;
        private Button bt_Salir;
    }
}