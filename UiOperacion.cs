namespace Gestordeprestamo;

internal static class UiOperacion
{
    internal static void Intentar(IWin32Window owner, Action accion)
    {
        try { accion(); }
        catch (Exception ex) { MessageBox.Show(owner, ex.Message, "SCIP", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    internal static void Tabla(DataGridView grid)
    {
        grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true; grid.MultiSelect = false; grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White; grid.ForeColor = Color.Black;
    }
    internal static void Cabecera(Form form, Panel? panel = null)
    {
        panel ??= new Panel(); panel.Controls.Clear(); panel.Dock = DockStyle.Top; panel.Height = 65;
        panel.BackColor = Color.FromArgb(44, 62, 80);
        var volver = new Button { Text = "Menú principal", Dock = DockStyle.Right, Width = 130, ForeColor = Color.Black };
        volver.Click += (_, _) => form.Close();
        panel.Controls.Add(new Label { Text = "SCIP · " + SesionActual.Nombre + " · " + SesionActual.Rol, ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0) });
        panel.Controls.Add(volver); form.Controls.Add(panel);
    }
}
