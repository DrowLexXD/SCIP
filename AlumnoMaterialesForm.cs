using System.Data;

namespace Gestordeprestamo;

internal sealed class AlumnoMaterialesForm : UserControl
{
    public AlumnoMaterialesForm(string matricula)
    {
        Dock = DockStyle.Fill;
        var grid = new DataGridView { Dock = DockStyle.Fill };
        UiOperacion.Tabla(grid);
        Controls.Add(new Panel { Dock = DockStyle.Top, Height = 44, Controls = { new Label { Text = "Materiales prestados (no devueltos) - " + matricula, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 12, FontStyle.Bold) } } });
        Controls.Add(grid);
        Load += (_, _) =>
        {
            try
            {
                var t = MySQLConnection.Consultar(@"SELECT DISTINCT p.idPrestamo AS Folio, p.fechaPrestamo AS FechaPrestamo, p.fechaDevolucion AS DevPrevista, p.Status
                    FROM prestamos p
                    JOIN alumno a ON a.idAlumno=p.idAlumno
                    WHERE a.Matricula=@p0 AND p.Status<>'DEVUELTO'
                    ORDER BY p.idPrestamo DESC", matricula);
                grid.DataSource = t;
            }
            catch (Exception ex) { MessageBox.Show(FindForm(), ex.Message, "SCIP", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        };
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        // 
        // AlumnoMaterialesForm
        // 
        Name = "AlumnoMaterialesForm";
        Size = new Size(1067, 791);
        ResumeLayout(false);

    }
}
