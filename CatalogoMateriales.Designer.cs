namespace Gestordeprestamo
{
    partial class Form2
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panelTop = new Panel();
            lblLogo = new Label();
            lblUsuario = new Label();
            btnCerrar = new Button();
            lblMenu = new Label();
            label1 = new Label();
            groupBox1 = new GroupBox();
            bt_Habilitar = new Button();
            bt_Registrar = new Button();
            button1 = new Button();
            tb_Foto = new TextBox();
            tb_Descripcion = new TextBox();
            tb_CostoD = new TextBox();
            tb_Nombre = new TextBox();
            tb_ClaveMateriales = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dgv_Materiales = new DataGridView();
            ID_Material = new DataGridViewTextBoxColumn();
            Clave_Material = new DataGridViewTextBoxColumn();
            Nombre_Material = new DataGridViewTextBoxColumn();
            Descripcion_Material = new DataGridViewTextBoxColumn();
            Costo_Material = new DataGridViewTextBoxColumn();
            Foto_Material = new DataGridViewTextBoxColumn();
            Estado_Materiales = new DataGridViewTextBoxColumn();
            label7 = new Label();
            bt_Salir = new Button();
            panelTop.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Materiales).BeginInit();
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
            panelTop.Size = new Size(1205, 74);
            panelTop.TabIndex = 1;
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
            lblUsuario.Location = new Point(1854, 20);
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
            btnCerrar.Location = new Point(2242, 18);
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
            lblMenu.Location = new Point(46, 118);
            lblMenu.Margin = new Padding(4, 0, 4, 0);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(302, 28);
            lblMenu.TabIndex = 2;
            lblMenu.Text = "Catálogo de Materiales";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(46, 161);
            label1.Name = "label1";
            label1.Size = new Size(510, 28);
            label1.TabIndex = 3;
            label1.Text = "Administra el inventario de materiales de los laboratorios";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(bt_Habilitar);
            groupBox1.Controls.Add(bt_Registrar);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(tb_Foto);
            groupBox1.Controls.Add(tb_Descripcion);
            groupBox1.Controls.Add(tb_CostoD);
            groupBox1.Controls.Add(tb_Nombre);
            groupBox1.Controls.Add(tb_ClaveMateriales);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("MS UI Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(46, 213);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1138, 402);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos";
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
            bt_Habilitar.Click += bt_Habilitar_Click;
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
            bt_Registrar.Click += bt_Registrar_Click;
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(786, 326);
            button1.Name = "button1";
            button1.Size = new Size(156, 52);
            button1.TabIndex = 10;
            button1.Text = "Modificar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tb_Foto
            // 
            tb_Foto.Font = new Font("Segoe UI", 10F);
            tb_Foto.Location = new Point(746, 265);
            tb_Foto.Name = "tb_Foto";
            tb_Foto.Size = new Size(358, 34);
            tb_Foto.TabIndex = 9;
            // 
            // tb_Descripcion
            // 
            tb_Descripcion.Font = new Font("Segoe UI", 10F);
            tb_Descripcion.Location = new Point(746, 66);
            tb_Descripcion.Multiline = true;
            tb_Descripcion.Name = "tb_Descripcion";
            tb_Descripcion.Size = new Size(358, 169);
            tb_Descripcion.TabIndex = 8;
            // 
            // tb_CostoD
            // 
            tb_CostoD.Font = new Font("Segoe UI", 10F);
            tb_CostoD.Location = new Point(315, 265);
            tb_CostoD.Name = "tb_CostoD";
            tb_CostoD.Size = new Size(206, 34);
            tb_CostoD.TabIndex = 7;
            // 
            // tb_Nombre
            // 
            tb_Nombre.Font = new Font("Segoe UI", 10F);
            tb_Nombre.Location = new Point(163, 170);
            tb_Nombre.Name = "tb_Nombre";
            tb_Nombre.Size = new Size(358, 34);
            tb_Nombre.TabIndex = 6;
            // 
            // tb_ClaveMateriales
            // 
            tb_ClaveMateriales.Font = new Font("Segoe UI", 10F);
            tb_ClaveMateriales.Location = new Point(163, 66);
            tb_ClaveMateriales.Name = "tb_ClaveMateriales";
            tb_ClaveMateriales.Size = new Size(358, 34);
            tb_ClaveMateriales.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(594, 268);
            label6.Name = "label6";
            label6.Size = new Size(134, 24);
            label6.TabIndex = 4;
            label6.Text = "Fotografía: ";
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
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(42, 268);
            label4.Name = "label4";
            label4.Size = new Size(241, 24);
            label4.TabIndex = 2;
            label4.Text = "Costo de Devolución:";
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
            // dgv_Materiales
            // 
            dgv_Materiales.AllowUserToAddRows = false;
            dgv_Materiales.AllowUserToDeleteRows = false;
            dgv_Materiales.AllowUserToOrderColumns = true;
            dgv_Materiales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_Materiales.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dgv_Materiales.BackgroundColor = Color.PowderBlue;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.Info;
            dataGridViewCellStyle1.SelectionBackColor = Color.DarkBlue;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgv_Materiales.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgv_Materiales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Materiales.Columns.AddRange(new DataGridViewColumn[] { ID_Material, Clave_Material, Nombre_Material, Descripcion_Material, Costo_Material, Foto_Material, Estado_Materiales });
            dgv_Materiales.Location = new Point(46, 692);
            dgv_Materiales.Name = "dgv_Materiales";
            dgv_Materiales.RowHeadersWidth = 62;
            dgv_Materiales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_Materiales.Size = new Size(1138, 270);
            dgv_Materiales.TabIndex = 5;
            dgv_Materiales.DoubleClick += dgv_Materiales_DoubleClick;
            // 
            // ID_Material
            // 
            ID_Material.HeaderText = "ID";
            ID_Material.MinimumWidth = 8;
            ID_Material.Name = "ID_Material";
            // 
            // Clave_Material
            // 
            Clave_Material.HeaderText = "Clave de identificación";
            Clave_Material.MinimumWidth = 8;
            Clave_Material.Name = "Clave_Material";
            // 
            // Nombre_Material
            // 
            Nombre_Material.HeaderText = "Nombre";
            Nombre_Material.MinimumWidth = 8;
            Nombre_Material.Name = "Nombre_Material";
            // 
            // Descripcion_Material
            // 
            Descripcion_Material.HeaderText = "Descripción";
            Descripcion_Material.MinimumWidth = 8;
            Descripcion_Material.Name = "Descripcion_Material";
            // 
            // Costo_Material
            // 
            Costo_Material.HeaderText = "Costo de Devolución";
            Costo_Material.MinimumWidth = 8;
            Costo_Material.Name = "Costo_Material";
            // 
            // Foto_Material
            // 
            Foto_Material.HeaderText = "Fotografía";
            Foto_Material.MinimumWidth = 8;
            Foto_Material.Name = "Foto_Material";
            // 
            // Estado_Materiales
            // 
            Estado_Materiales.HeaderText = "Estado";
            Estado_Materiales.MinimumWidth = 8;
            Estado_Materiales.Name = "Estado_Materiales";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(46, 642);
            label7.Name = "label7";
            label7.Size = new Size(1069, 28);
            label7.TabIndex = 6;
            label7.Text = "Selecciona un registro para cargar sus datos. Edita, da de baja o habilita el registro con los comandos de la parte superior.";
            // 
            // bt_Salir
            // 
            bt_Salir.Font = new Font("MS UI Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bt_Salir.ForeColor = SystemColors.ActiveCaptionText;
            bt_Salir.Location = new Point(994, 977);
            bt_Salir.Name = "bt_Salir";
            bt_Salir.Size = new Size(156, 52);
            bt_Salir.TabIndex = 12;
            bt_Salir.Text = "SALIR";
            bt_Salir.UseVisualStyleBackColor = true;
            bt_Salir.Click += bt_Salir_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(44, 62, 80);
            ClientSize = new Size(1205, 1050);
            Controls.Add(bt_Salir);
            Controls.Add(label7);
            Controls.Add(dgv_Materiales);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(lblMenu);
            Controls.Add(panelTop);
            ForeColor = SystemColors.ButtonHighlight;
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Materiales).EndInit();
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
        private TextBox tb_CostoD;
        private TextBox tb_Nombre;
        private TextBox tb_ClaveMateriales;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox tb_Foto;
        private TextBox tb_Descripcion;
        private Button bt_Registrar;
        private Button button1;
        private DataGridView dgv_Materiales;
        private Label label7;
        private Button bt_Habilitar;
        private DataGridViewTextBoxColumn ID_Material;
        private DataGridViewTextBoxColumn Clave_Material;
        private DataGridViewTextBoxColumn Nombre_Material;
        private DataGridViewTextBoxColumn Descripcion_Material;
        private DataGridViewTextBoxColumn Costo_Material;
        private DataGridViewTextBoxColumn Foto_Material;
        private DataGridViewTextBoxColumn Estado_Materiales;
        private Button bt_Salir;
    }
}