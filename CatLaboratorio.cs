using System.Collections;
using System.Data;


namespace Gestordeprestamo
{
    public partial class CatLaboratorio : Form
    {
        public CatLaboratorio()
        {
            InitializeComponent();
        }

        private void CatLaboratorio_Load(object sender, EventArgs e)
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
                string sql = "SELECT * FROM  laboratorios;";

                //Enviamos a ejecutar la consulta y recuperamos el DataSet.
                DataSet dsLaboratorios = objMySqlBD.obtenerDatos(sql);

                //Asignamos el DataSet al DataGridView
                dgv_Laboratorios.DataSource = dsLaboratorios;
                dgv_Laboratorios.DataMember = "Resultado";

                //Cerramos la conexión
                objMySqlBD.cerrarConexion();
                dgv_Laboratorios.Columns[0].HeaderText = "ID Laboratorio";
                dgv_Laboratorios.Columns[1].HeaderText = "Clave";
                dgv_Laboratorios.Columns[2].HeaderText = "Nombre";
                dgv_Laboratorios.Columns[3].HeaderText = "Descripción";
                dgv_Laboratorios.Columns[4].HeaderText = "Estado";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Base de Datos");
            }
        }
        private void limpiarCampos()
        {
            tb_ClaveLaboratorio.Text = "";
            tb_NombreLaboratorio.Text = "";
            tb_DescripcionLaboratorio.Text = "";
        }

        private void bt_Registrar_Click(object sender, EventArgs e)
        {
            if (bt_Registrar.Text == "Cancelar")
            {
                limpiarCampos();
                bt_Registrar.Text = "Registrar";
                bt_Habilitar.Enabled = false;
                bt_Modificar.Enabled = false;
                return;
            }
            //Creamos un objeto de la clase MySQLConnection para manejar la comunicación con la BD.
            MySQLConnection objMySqlBD = new MySQLConnection();
            ArrayList sql = new ArrayList();
            try
            {
                //Intentamos conectar a la BD 
                if (!objMySqlBD.conectar())
                    return;
                //Definimos la consulta a ejecutar.
                sql.Add("INSERT INTO Laboratorios VALUES(null,'" + tb_ClaveLaboratorio.Text + "','" + tb_NombreLaboratorio.Text + "'," + tb_DescripcionLaboratorio.Text + ",'" + "Activo" + ");");

                //Enviamos a ejecutar la consulta y confirmamos el resultado.
                if (objMySqlBD.ejecutarTransaccion(sql))
                {
                    MessageBox.Show(this, "El Laboratorio se ha guardado correctamente", "Catálogo de Laboratorios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                objMySqlBD.cerrarConexion();
                cargarDatos();
                limpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al Guardar el Laboratorio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgv_Laboratorios_DoubleClick(object sender, EventArgs e)
        {
            int f = dgv_Laboratorios.CurrentCellAddress.Y;
            tb_ClaveLaboratorio.Text = Convert.ToString(dgv_Laboratorios.Rows[f].Cells[1].Value);
            tb_NombreLaboratorio.Text = Convert.ToString(dgv_Laboratorios.Rows[f].Cells[2].Value);
            tb_DescripcionLaboratorio.Text = Convert.ToString(dgv_Laboratorios.Rows[f].Cells[3].Value);


            bt_Modificar.Enabled = true;
            bt_Habilitar.Enabled = true;
            bt_Registrar.Text = "Cancelar";
            string Estado = (string)dgv_Laboratorios.Rows[f].Cells[4].Value;
            if (Estado == "Activo")
            {
                bt_Habilitar.Text = "Inhabilitar";
            }
            else
            {
                bt_Habilitar.Text = "Habilitar";
            }
        }

        private void bt_Modificar_Click(object sender, EventArgs e)
        {
            //Creamos un objeto de la clase MySQLConnection para manejar la comunicación con la BD.
            MySQLConnection objMySqlBD = new MySQLConnection();
            ArrayList sql = new ArrayList();
            int y = dgv_Laboratorios.CurrentCellAddress.Y;


            try
            {
                //Intentamos conectar a la BD 
                if (!objMySqlBD.conectar())
                    return;
                //Definimos la consulta a ejecutar
                sql.Add("UPDATE Laboratorios SET clave = '" + tb_ClaveLaboratorio.Text + "',Nombre = '" + tb_NombreLaboratorio.Text + "',Descripcion = '" + tb_DescripcionLaboratorio.Text + "' WHERE idLaboratorio= '" + dgv_Laboratorios.Rows[y].Cells[0].Value + "';");
                //Enviamos a ejecutar la consulta y confirmamos el resultado.
                if (objMySqlBD.ejecutarTransaccion(sql))
                {
                    MessageBox.Show(this, "El Laboratorio se ha ACTUALIZADO correctamente", "Catálogo de Laboratorios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                objMySqlBD.cerrarConexion();
                cargarDatos();
                limpiarCampos();
                bt_Modificar.Enabled = false;
                bt_Habilitar.Enabled = false;
                bt_Registrar.Text = "Registrar";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al ACTUALIZAR los datos del Laboratorio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bt_Habilitar_Click(object sender, EventArgs e)
        {
            MySQLConnection objMySqlBD = new MySQLConnection();
            ArrayList sql = new ArrayList();
            int y = dgv_Laboratorios.CurrentCellAddress.Y;
            if (bt_Habilitar.Text == "Habilitar")
            {
                try
                {
                    //Intentamos conectar a la BD 
                    if (!objMySqlBD.conectar())
                        return;
                    //Definimos la consulta a ejecutar
                    sql.Add("UPDATE Laboratorios SET estado = '" + "Activo" + "' WHERE idLaboratorio= '" + dgv_Laboratorios.Rows[y].Cells[0].Value + "';");
                    //Enviamos a ejecutar la consulta y confirmamos el resultado.
                    if (objMySqlBD.ejecutarTransaccion(sql))
                    {
                        MessageBox.Show(this, "El Laboratorio se ha ACTUALIZADO correctamente", "Catálogo de Laboratorios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    objMySqlBD.cerrarConexion();
                    cargarDatos();
                    limpiarCampos();
                    bt_Modificar.Enabled = false;
                    bt_Habilitar.Enabled = false;
                    bt_Registrar.Text = "Registrar";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Error al ACTUALIZAR los datos del Laboratorio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                limpiarCampos();
                bt_Registrar.Text = "Registrar";
                bt_Habilitar.Enabled = false;
                bt_Modificar.Enabled = false;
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
                    sql.Add("UPDATE Laboratorios SET estado = '" + "Inactivo" + "' WHERE idLaboratorio= '" + dgv_Laboratorios.Rows[y].Cells[0].Value + "';");
                    //Enviamos a ejecutar la consulta y confirmamos el resultado.
                    if (objMySqlBD.ejecutarTransaccion(sql))
                    {
                        MessageBox.Show(this, "El Laboratorio se ha ACTUALIZADO correctamente", "Catálogo de Laboratorios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    objMySqlBD.cerrarConexion();
                    cargarDatos();
                    limpiarCampos();
                    bt_Modificar.Enabled = false;
                    bt_Habilitar.Enabled = false;
                    bt_Registrar.Text = "Registrar";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Error al ACTUALIZAR los datos del Laboratorio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                limpiarCampos();
                bt_Registrar.Text = "Registrar";
                bt_Habilitar.Enabled = false;
                bt_Modificar.Enabled = false;
                return;
            }
        }

        private void bt_Salir_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
