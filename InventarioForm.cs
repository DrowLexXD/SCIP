using System.Data;
using MySql.Data.MySqlClient;

namespace Gestordeprestamo;

internal sealed class InventarioForm : Form
{
    private readonly int idMaterial;
    private readonly DataGridView grid;
    private readonly NumericUpDown cantidad = new() { Minimum = 1, Maximum = 1000, Value = 1, Width = 100 };
    private readonly DateTimePicker fecha = new() { Value = DateTime.Today, Width = 140 };
    private readonly ComboBox lab = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200, DisplayMember = "Nombre", ValueMember = "IdLaboratorio",
        DataSource = MySQLConnection.Consultar("SELECT IdLaboratorio,Nombre FROM laboratorios WHERE estado='Activo' ORDER BY Nombre") };
    private readonly Label existencia = new() { AutoSize = true, Margin = new Padding(12, 6, 0, 0) };

    public InventarioForm(int idMaterial)
    {
        this.idMaterial = idMaterial;
        Text = "Existencias";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(900, 520);
        MinimumSize = new Size(760, 420);
        grid = new DataGridView { Dock = DockStyle.Fill };
        var reg = new Button { Text = "Agregar existencias", AutoSize = true };
        reg.Click += (_, _) => Guardar();
        var ver = new Button { Text = "Refrescar", AutoSize = true };
        ver.Click += (_, _) => { Cargar(); ActualizarExistencia(); };
        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(8), WrapContents = false };
        barra.Controls.AddRange(new Control[] { new Label { Text = "Cantidad", AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, cantidad, fecha, lab, reg, ver, existencia });
        Controls.Add(grid); Controls.Add(barra);
        Load += (_, _) => { UiOperacion.Tabla(grid); Cargar(); ActualizarExistencia(); };
    }

    private void Cargar()
    {
        grid.DataSource = MySQLConnection.Consultar(@"SELECT e.idEjemplar, e.numEjemplar AS Ejemplar, l.Nombre AS Laboratorio, e.FechaCompra AS Compra, e.FechaRegistro AS Registro,
            CASE e.Status WHEN 1 THEN 'Disponible' ELSE 'Dado de baja' END AS Estado,
            CASE e.Prestado WHEN 1 THEN 'Sí' ELSE 'No' END AS Prestado
            FROM ejemplares e JOIN laboratorios l ON l.IdLaboratorio=e.idLaboratorio WHERE e.idMateriales=@p0 ORDER BY e.idEjemplar DESC", idMaterial);
    }

    private void ActualizarExistencia()
    {
        var t = MySQLConnection.Consultar(@"SELECT SUM(Status=1), SUM(Status=1 AND Prestado=1) FROM ejemplares WHERE idMateriales=@p0", idMaterial);
        int total = t.Rows[0][0] == DBNull.Value ? 0 : Convert.ToInt32(t.Rows[0][0]);
        int prestados = t.Rows[0][1] == DBNull.Value ? 0 : Convert.ToInt32(t.Rows[0][1]);
        existencia.Text = $"Existencia actual: {total} (prestados: {prestados})";
    }

    private void Guardar()
    {
        UiOperacion.Intentar(this, () =>
        {
            if (lab.SelectedValue == null) throw new InvalidOperationException("Seleccione laboratorio.");
            int total = Convert.ToInt32(cantidad.Value);
            using var c = MySQLConnection.Abrir();
            using var tx = c.BeginTransaction();
            int siguiente = Convert.ToInt32(MySQLConnection.Consultar(c, tx,
                "SELECT COALESCE(MAX(CAST(numEjemplar AS UNSIGNED)),0) FROM ejemplares WHERE idMateriales=@p0 AND numEjemplar REGEXP '^[0-9]+$'", idMaterial).Rows[0][0]) + 1;
            for (int i = 0; i < total; i++)
            {
                while (NumeroExiste(c, tx, siguiente)) siguiente++;
                MySQLConnection.Ejecutar(c, tx,
                    "INSERT INTO ejemplares(numEjemplar,idMateriales,FechaCompra,FechaRegistro,Status,Prestado,idLaboratorio) VALUES(@p0,@p1,@p2,CURDATE(),1,0,@p3)",
                    siguiente.ToString(), idMaterial, fecha.Value.Date, lab.SelectedValue);
                siguiente++;
            }
            tx.Commit();
            cantidad.Value = 1;
            Cargar();
            ActualizarExistencia();
        });
    }

    private bool NumeroExiste(MySqlConnection c, MySqlTransaction tx, int numero) =>
        MySQLConnection.Consultar(c, tx, "SELECT 1 FROM ejemplares WHERE idMateriales=@p0 AND numEjemplar=@p1 LIMIT 1", idMaterial, numero.ToString()).Rows.Count > 0;
}
