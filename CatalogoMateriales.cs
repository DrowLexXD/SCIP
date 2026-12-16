using System.Collections;
using System.Data;


namespace Gestordeprestamo
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            //Creamos un objeto de la clase MySQLConnection para manejar la comunicación con la BD.
            MySQLConnection objMySqlBD = new MySQLConnection();
            ArrayList sql = new ArrayList();
            double precio = Double.Parse(tb_CostoD.Text);
            int y = dgv_Materiales.CurrentCellAddress.Y;



            try
            {
                //Intentamos conectar a la BD 
                if (!objMySqlBD.conectar())
                    return;
                //Definimos la consulta a ejecutar
                sql.Add("UPDATE Materiales SET clave = '" + tb_ClaveMateriales.Text + "',Nombre = '" + tb_Nombre.Text + "',Descripcion = '" + tb_Descripcion.Text + "',CostoDevolucion= '" + precio + "',fotografia= '" + tb_Foto.Text + "' WHERE idMateriales= '" + dgv_Materiales.Rows[y].Cells[0].Value + "';");
                //Enviamos a ejecutar la consulta y confirmamos el resultado.
                if (objMySqlBD.ejecutarTransaccion(sql))
                {
                    MessageBox.Show(this, "El Material se ha ACTUALIZADO correctamente", "Catálogo de Materiales", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                objMySqlBD.cerrarConexion();
                cargarDatos();
                limpiarCampos();
                button1.Enabled = false;
                bt_Registrar.Text = "Guardar";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al ACTUALIZAR los datos del Material", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            cargarDatos();
        }
        private void cargarDatos()
        {
            //Creamos un objeto de la clase MySQLConnection para manejar la comunicación con la BD.
            MySQLConnection objMySqlBD = new MySQLConnection();
            try
            {
                //Intentamos conectarnos a la BD.
                if (!objMySqlBD.conectar())
                    return;

                // Definimos la consulta a ejecutar
                string sql = "SELECT * FROM  materiales;";

                //Enviamos a ejecutar la consulta y recuperamos el DataSet.
                DataSet dsMateriales = objMySqlBD.obtenerDatos(sql);

                //Asignamos el DataSet al DataGridView
                dgv_Materiales.DataSource = dsMateriales;
                dgv_Materiales.DataMember = "Resultado";

                //Cerramos la conexión
                objMySqlBD.cerrarConexion();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Base de Datos");
            }
        }
        private void limpiarCampos()
        {
            tb_ClaveMateriales.Text = "";
            tb_Nombre.Text = "";
            tb_Descripcion.Text = "";
            tb_Foto.Text = "";
            tb_CostoD.Text = "0.00";
        }

        private void bt_Registrar_Click(object sender, EventArgs e)
        {
            if (bt_Registrar.Text == "Cancelar")
            {
                limpiarCampos();
                bt_Registrar.Text = "Registrar";
                button1.Enabled = false;
                return;
            }
            //Creamos un objeto de la clase MySQLConnection para manejar la comunicación con la BD.
            MySQLConnection objMySqlBD = new MySQLConnection();
            ArrayList sql = new ArrayList();
            double precio = Double.Parse(tb_CostoD.Text);
            try
            {
                //Intentamos conectar a la BD 
                if (!objMySqlBD.conectar())
                    return;
                //Definimos la consulta a ejecutar.
                sql.Add("INSERT INTO Materiales VALUES(null,'" + tb_ClaveMateriales.Text + "','" + tb_Nombre.Text + "'," + tb_Descripcion.Text + ",'" + precio + "'," + tb_Foto.Text + "'," + "Activo" + ");");

                //Enviamos a ejecutar la consulta y confirmamos el resultado.
                if (objMySqlBD.ejecutarTransaccion(sql))
                {
                    MessageBox.Show(this, "El Material se ha guardado correctamente", "Catálogo de Discos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                objMySqlBD.cerrarConexion();
                cargarDatos();
                limpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al Guardar el Material", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgv_Materiales_DoubleClick(object sender, EventArgs e)
        {
            int f = dgv_Materiales.CurrentCellAddress.Y;
            tb_ClaveMateriales.Text = Convert.ToString(dgv_Materiales.Rows[f].Cells[1].Value);
            tb_Nombre.Text = Convert.ToString(dgv_Materiales.Rows[f].Cells[2].Value);
            tb_Descripcion.Text = Convert.ToString(dgv_Materiales.Rows[f].Cells[3].Value);
            tb_CostoD.Text = Convert.ToString(Convert.ToDouble(dgv_Materiales.Rows[f].Cells[3].Value));
            tb_Foto.Text = Convert.ToString(dgv_Materiales.Rows[f].Cells[4].Value);


            button1.Enabled = true;
            bt_Habilitar.Enabled = true;
            bt_Registrar.Text = "Cancelar";
        }

        private void bt_Salir_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void bt_Habilitar_Click(object sender, EventArgs e)
        {
            MySQLConnection objMySqlBD = new MySQLConnection();
            ArrayList sql = new ArrayList();
            int y = dgv_Materiales.CurrentCellAddress.Y;
            if (bt_Habilitar.Text == "Habilitar")
            {
                try
                {
                    //Intentamos conectar a la BD 
                    if (!objMySqlBD.conectar())
                        return;
                    //Definimos la consulta a ejecutar
                    sql.Add("UPDATE Materiales SET estado = '" + "Activo" + "' WHERE idMateriales= '" + dgv_Materiales.Rows[y].Cells[0].Value + "';");
                    //Enviamos a ejecutar la consulta y confirmamos el resultado.
                    if (objMySqlBD.ejecutarTransaccion(sql))
                    {
                        MessageBox.Show(this, "El Material se ha ACTUALIZADO correctamente", "Catálogo de Materiales", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    objMySqlBD.cerrarConexion();
                    cargarDatos();
                    limpiarCampos();
                    button1.Enabled = false;
                    bt_Habilitar.Enabled = false;
                    bt_Registrar.Text = "Registrar";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Error al ACTUALIZAR los datos del Material", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                limpiarCampos();
                bt_Registrar.Text = "Registrar";
                bt_Habilitar.Enabled = false;
                button1.Enabled = false;
                return;
            }
            else
            {
                try
                {
                    //Intentamos conectar a la BD 
                    if (!objMySqlBD.conectar())
                        return;
                    //Definimos la consulta a ejecutar
                    sql.Add("UPDATE Laboratorios SET estado = '" + "Inactivo" + "' WHERE idMateriales= '" + dgv_Materiales.Rows[y].Cells[0].Value + "';");
                    //Enviamos a ejecutar la consulta y confirmamos el resultado.
                    if (objMySqlBD.ejecutarTransaccion(sql))
                    {
                        MessageBox.Show(this, "El Material se ha ACTUALIZADO correctamente", "Catálogo de Materiales", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    objMySqlBD.cerrarConexion();
                    cargarDatos();
                    limpiarCampos();
                    button1.Enabled = false;
                    bt_Habilitar.Enabled = false;
                    bt_Registrar.Text = "Registrar";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Error al ACTUALIZAR los datos del Material", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                limpiarCampos();
                bt_Registrar.Text = "Registrar";
                bt_Habilitar.Enabled = false;
                button1.Enabled = false;
                return;
            }
        }
    }

}
