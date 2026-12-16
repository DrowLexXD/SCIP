using System.Data;
using System.Drawing.Imaging;

namespace Gestordeprestamo;

// Reutiliza controles y grupos del diseñador; unifica búsqueda y edición de los catálogos.
internal sealed class CatalogoEditor
{
    private readonly Form form;
    private readonly string tabla;
    private readonly DataGridView grid;
    private readonly Dictionary<string, Control> campos;
    private readonly Button btnAgregar, btnModificar, btnBaja, btnNuevo;
    private int? id;
    private byte[]? imagen;
    private bool imagenCambiada;
    private readonly PictureBox foto = new() { SizeMode = PictureBoxSizeMode.Zoom, Width = 100, Height = 70 };
    private DataTable? datos;
    private readonly TextBox buscar = new() { Width = 300, PlaceholderText = "Buscar registro…" };
    internal CatalogoEditor(Form form, string tabla, GroupBox grupo, DataGridView grid,
        Button guardar, Button actualizar, Button baja, Dictionary<string, Control> campos, Panel cabecera)
    {
        this.form = form; this.tabla = tabla; this.grid = grid; this.campos = campos;
        guardar.Visible = actualizar.Visible = baja.Visible = false;
        var esAdmin = string.Equals(SesionActual.Rol, "Administrador", StringComparison.OrdinalIgnoreCase);
        if (!esAdmin && tabla != "materiales") throw new InvalidOperationException("Solo el administrador puede acceder a este catálogo.");
        form.SuspendLayout();
        var titulo = form.Text = "Catálogo de " + (tabla == "alumno" ? "alumnos" : tabla == "laboratorista" ? "laboratoristas" : tabla);
        form.ClientSize = new Size(1100, 740);
        form.MinimumSize = new Size(900, 650);
        form.StartPosition = FormStartPosition.CenterParent;
        form.BackColor = Color.FromArgb(244, 246, 248); form.ForeColor = Color.FromArgb(44, 62, 80);
        var principal = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 1, RowCount = 4 };
        principal.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        principal.RowStyles.Add(new RowStyle(SizeType.Absolute, 310));
        principal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        principal.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var entradas = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 6, Padding = new Padding(10) };
        entradas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16)); entradas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        entradas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16)); entradas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        entradas.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        for (int i = 0; i < 4; i++) entradas.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        entradas.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        int n = 0;
        foreach (var (nombre, control) in campos)
        {
            int row = 1 + n / 2, col = (n % 2) * 2;
            entradas.Controls.Add(new Label { Text = Etiqueta(nombre), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoSize = true }, col, row);
            control.Dock = DockStyle.Fill; control.Margin = new Padding(5); control.Font = new Font("Segoe UI", 10); control.Enabled = esAdmin || tabla == "materiales";
            entradas.Controls.Add(control, col + 1, row); n++;
        }
        var acciones = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        string sustantivo = tabla switch
        {
            "laboratorios" => "laboratorio",
            "materiales" => "material",
            "laboratorista" => "laboratorista",
            "alumno" => "alumno",
            _ => "registro"
        };
        btnAgregar = new Button { Text = "Agregar " + sustantivo, AutoSize = true, MinimumSize = new Size(150, 36), Font = new Font("Segoe UI", 9), ForeColor = Color.Black };
        btnModificar = new Button { Text = "Modificar", AutoSize = true, MinimumSize = new Size(120, 36), Font = new Font("Segoe UI", 9), ForeColor = Color.Black };
        btnBaja = new Button { Text = "Dar de baja", AutoSize = true, MinimumSize = new Size(130, 36), Font = new Font("Segoe UI", 9), ForeColor = Color.Black };
        btnNuevo = new Button { Text = "Nuevo", AutoSize = true, MinimumSize = new Size(90, 36), Font = new Font("Segoe UI", 9), ForeColor = Color.Black };
        btnAgregar.Click += (_, _) => UiOperacion.Intentar(form, () => Guardar(false));
        btnModificar.Click += (_, _) => UiOperacion.Intentar(form, () => Guardar(true));
        btnBaja.Click += (_, _) => UiOperacion.Intentar(form, DarBaja);
        btnNuevo.Click += (_, _) => Nuevo();
        foreach (var boton in new[] { btnAgregar, btnModificar, btnBaja, btnNuevo }) acciones.Controls.Add(boton);
        if (!esAdmin && tabla == "materiales") { btnAgregar.Visible = false; btnBaja.Visible = false; btnNuevo.Visible = false; }
        if (!esAdmin && tabla != "materiales") { btnAgregar.Visible = btnModificar.Visible = btnBaja.Visible = btnNuevo.Visible = false; }
        entradas.Controls.Add(acciones, 0, 0); entradas.SetColumnSpan(acciones, 4);
        if (tabla == "materiales")
        {
            var imagenBtn = new Button { Text = "Cargar imagen", Size = new Size(130, 36) };
            imagenBtn.Click += (_, _) => UiOperacion.Intentar(form, CargarImagen); acciones.Controls.Add(imagenBtn);
            entradas.Controls.Add(foto, 3, 4);
            var ejemplares = new Button { Text = "Existencias", Size = new Size(100, 36) };
            ejemplares.Click += (_, _) => UiOperacion.Intentar(form, () => { if (id == null) throw new InvalidOperationException("Seleccione un material."); using var f = new InventarioForm(id.Value); f.ShowDialog(form); Recargar(); });
            acciones.Controls.Add(ejemplares);
        }
        grupo.Controls.Clear(); grupo.Controls.Add(entradas); grupo.Dock = DockStyle.Fill; grupo.Text = "Datos del registro";
        grupo.Font = new Font("Segoe UI", 10); grupo.ForeColor = form.ForeColor;
        var barra = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0) };
        var btnBuscar = new Button { Text = "Buscar", AutoSize = true }; btnBuscar.Click += (_, _) => Filtrar();
        buscar.TextChanged += (_, _) => Filtrar(); barra.Controls.Add(buscar); barra.Controls.Add(btnBuscar);
        barra.Controls.Add(new Label { Text = "Seleccione una fila para editarla.", AutoSize = true, Margin = new Padding(16, 5, 0, 0) });
        grid.Columns.Clear(); grid.AutoGenerateColumns = true; UiOperacion.Tabla(grid); grid.Dock = DockStyle.Fill;
        grid.CellClick += (_, e) => { if (e.RowIndex >= 0) UiOperacion.Intentar(form, Seleccionar); };
        principal.Controls.Add(new Label { Text = titulo, Font = new Font("Segoe UI", 17, FontStyle.Bold), Dock = DockStyle.Fill }, 0, 0);
        principal.Controls.Add(grupo, 0, 1); principal.Controls.Add(barra, 0, 2); principal.Controls.Add(grid, 0, 3);
        form.Controls.Clear(); form.Controls.Add(principal);
        UiOperacion.Cabecera(form, cabecera);
        form.ResumeLayout();
        form.Shown += (_, _) => UiOperacion.Intentar(form, Recargar);
        form.FormClosed += (_, _) => foto.Image?.Dispose();
        Nuevo();
    }
    internal void Recargar()
    {
        datos = CatalogoRepository.Listar(tabla); grid.DataSource = datos; Filtrar();
        if (grid.Columns.Count > 0) grid.Columns[0].HeaderText = "ID";
    }
    private void Filtrar()
    {
        if (datos == null) return;
        var texto = buscar.Text.Trim();
        var filas = datos.AsEnumerable().Where(r => r.ItemArray.Any(v => Convert.ToString(v)?.Contains(texto, StringComparison.CurrentCultureIgnoreCase) == true));
        grid.DataSource = filas.Any() ? filas.CopyToDataTable() : datos.Clone();
    }
    internal void Seleccionar()
    {
        if (grid.CurrentRow?.DataBoundItem is not DataRowView fila) return;
        id = Convert.ToInt32(fila.Row[0]);
        foreach (var (nombre, control) in campos)
        {
            if (control is ComboBox combo && combo.ValueMember.Length > 0) combo.SelectedValue = fila[nombre];
            else control.Text = Convert.ToString(fila[nombre]) ?? "";
        }
        imagenCambiada = false;
        if (tabla == "materiales")
        {
            var t = MySQLConnection.Consultar("SELECT fotografia FROM materiales WHERE idMateriales=@p0", id);
            imagen = t.Rows[0][0] as byte[]; MostrarImagen();
        }
        var esAdmin = string.Equals(SesionActual.Rol, "Administrador", StringComparison.OrdinalIgnoreCase);
        if (esAdmin) { btnModificar.Enabled = true; btnBaja.Enabled = true; }
        else { btnModificar.Enabled = tabla == "materiales" && id != null; btnBaja.Enabled = false; }
    }
    internal void Guardar(bool modificar, bool permitirPassword = true)
    {
        if (modificar && id == null) throw new InvalidOperationException("Seleccione un registro.");
        var valores = CatalogoRepository.Campos[tabla].Select(nombre => Valor(nombre)).ToArray();
        string? u = null, p = null;
        string? alumnoPass = null;
        string? labPass = null;
        if (tabla == "alumno" && permitirPassword)
        {
            if (!modificar)
            {
                var r = SolicitarCredencialAlumno(true);
                if (string.IsNullOrWhiteSpace(r)) throw new InvalidOperationException("La contraseña del alumno es obligatoria.");
                alumnoPass = r;
            }
            else
            {
                var r = SolicitarCredencialAlumno(false);
                if (!string.IsNullOrWhiteSpace(r)) alumnoPass = r;
            }
        }
        else if (tabla == "laboratorista" && permitirPassword)
        {
            if (!modificar)
            {
                var r = SolicitarCredencialLaboratorista(true);
                if (string.IsNullOrWhiteSpace(r)) throw new InvalidOperationException("La contraseña del laboratorista es obligatoria.");
                labPass = r;
            }
            else
            {
                var r = SolicitarCredencialLaboratorista(false);
                if (!string.IsNullOrWhiteSpace(r)) labPass = r;
            }
        }
        CatalogoRepository.Guardar(tabla, modificar ? id : null, valores, imagen, imagenCambiada, u, p, alumnoPass, labPass);
        Recargar(); Nuevo();
    }
    private string? SolicitarCredencialLaboratorista(bool obligatorio)
    {
        var usuario = campos.TryGetValue("numEmpleado", out var c) ? c.Text.Trim() : "";
        using var f = new Form { Text = obligatorio ? "Contraseña del laboratorista (obligatoria)" : "Cambiar contraseña (opcional)", StartPosition = FormStartPosition.CenterParent, Size = new Size(520, 240), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
        var lbl = new Label { Text = "Usuario de acceso = Número de empleado.", AutoSize = true, Location = new Point(12, 12) };
        var lu = new Label { Text = "Usuario:", Location = new Point(12, 44) };
        var tu = new TextBox { Text = usuario, Location = new Point(140, 40), Width = 340, ReadOnly = true, BackColor = SystemColors.Control };
        var lp = new Label { Text = "Contraseña:", Location = new Point(12, 82) };
        var tp = new TextBox { Location = new Point(140, 78), Width = 340, UseSystemPasswordChar = true, Font = new Font("Segoe UI", 10) };
        var hint = new Label { Text = obligatorio ? "Capture la contraseña inicial." : "Dejar vacío para no cambiar.", AutoSize = true, Location = new Point(12, 112), MaximumSize = new Size(460, 0), ForeColor = Color.DimGray };
        var ok = new Button { Text = "Aceptar", DialogResult = DialogResult.OK, Location = new Point(140, 150), Size = new Size(100, 34) };
        var cancel = new Button { Text = obligatorio ? "Cancelar" : "Omitir", DialogResult = DialogResult.Cancel, Location = new Point(260, 150), Size = new Size(100, 34) };
        f.Controls.AddRange([lbl, lu, tu, lp, tp, hint, ok, cancel]);
        f.AcceptButton = ok; f.CancelButton = cancel;
        if (f.ShowDialog(form) != DialogResult.OK) return null;
        if (string.IsNullOrWhiteSpace(tp.Text)) return obligatorio ? null : tp.Text;
        return tp.Text;
    }

    private string? SolicitarCredencialAlumno(bool obligatorio)
    {
        var usuario = campos.TryGetValue("Matricula", out var c) ? c.Text.Trim() : "";
        using var f = new Form { Text = obligatorio ? "Contraseña del alumno (obligatoria)" : "Cambiar contraseña (opcional)", StartPosition = FormStartPosition.CenterParent, Size = new Size(520, 240), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
        var lbl = new Label { Text = "Usuario de acceso = Matrícula.", AutoSize = true, Location = new Point(12, 12) };
        var lu = new Label { Text = "Usuario:", Location = new Point(12, 44) };
        var tu = new TextBox { Text = usuario, Location = new Point(140, 40), Width = 340, ReadOnly = true, BackColor = SystemColors.Control };
        var lp = new Label { Text = "Contraseña:", Location = new Point(12, 82) };
        var tp = new TextBox { Location = new Point(140, 78), Width = 340, UseSystemPasswordChar = true, Font = new Font("Segoe UI", 10) };
        var hint = new Label { Text = obligatorio ? "Capture la contraseña inicial." : "Dejar vacío para no cambiar.", AutoSize = true, Location = new Point(12, 112), MaximumSize = new Size(460, 0), ForeColor = Color.DimGray };
        var ok = new Button { Text = "Aceptar", DialogResult = DialogResult.OK, Location = new Point(140, 150), Size = new Size(100, 34) };
        var cancel = new Button { Text = obligatorio ? "Cancelar" : "Omitir", DialogResult = DialogResult.Cancel, Location = new Point(260, 150), Size = new Size(100, 34) };
        f.Controls.AddRange([lbl, lu, tu, lp, tp, hint, ok, cancel]);
        f.AcceptButton = ok; f.CancelButton = cancel;
        if (f.ShowDialog(form) != DialogResult.OK) return null;
        if (string.IsNullOrWhiteSpace(tp.Text)) return obligatorio ? null : tp.Text;
        return tp.Text;
    }
    private object? Valor(string nombre)
    {
        var c = campos[nombre];
        if (nombre == "CostoDevolucion")
        { if (!decimal.TryParse(c.Text, out decimal costo)) throw new InvalidOperationException("Costo inválido."); return costo; }
        if (nombre == "capacidad")
        { if (!int.TryParse(c.Text, out int capacidad) || capacidad < 0) throw new InvalidOperationException("Capacidad inválida."); return capacidad; }
        if (c is ComboBox combo && combo.ValueMember.Length > 0) return combo.SelectedValue;
        return c.Text.Trim();
    }
    internal void DarBaja()
    {
        if (id == null) throw new InvalidOperationException("Seleccione un registro.");
        if (MessageBox.Show(form, "¿Dar de baja el registro seleccionado?", "SCIP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        campos["estado"].Text = "Inactivo"; Guardar(true, false);
    }
    private void Nuevo()
    {
        id = null; imagen = null; imagenCambiada = false;
        foreach (var c in campos.Values) { if (c is ComboBox combo) combo.SelectedIndex = combo.Items.Count > 0 ? 0 : -1; else c.Text = ""; }
        if (campos.ContainsKey("CostoDevolucion")) campos["CostoDevolucion"].Text = "0.00";
        if (campos.ContainsKey("capacidad")) campos["capacidad"].Text = "0";
        campos["estado"].Text = "Activo";
        btnAgregar.Enabled = true; btnModificar.Enabled = btnBaja.Enabled = false; MostrarImagen();
    }
    private void CargarImagen()
    {
        using var dlg = new OpenFileDialog { Filter = "Imagen JPG o PNG|*.jpg;*.jpeg;*.png" };
        if (dlg.ShowDialog(form) != DialogResult.OK) return;
        if (new FileInfo(dlg.FileName).Length > 2 * 1024 * 1024) throw new InvalidOperationException("La imagen debe medir como máximo 2 MB.");
        byte[] bytes = File.ReadAllBytes(dlg.FileName);
        using var ms = new MemoryStream(bytes); using var img = Image.FromStream(ms);
        if (!img.RawFormat.Equals(ImageFormat.Jpeg) && !img.RawFormat.Equals(ImageFormat.Png)) throw new InvalidOperationException("Formato no admitido.");
        imagen = bytes; imagenCambiada = true; MostrarImagen();
    }
    private void MostrarImagen()
    {
        foto.Image?.Dispose(); foto.Image = null;
        if (imagen is { Length: > 0 }) { using var ms = new MemoryStream(imagen); using var img = Image.FromStream(ms); foto.Image = new Bitmap(img); }
    }
    internal static ComboBox Opciones(params string[] opciones)
    { var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }; c.Items.AddRange(opciones); c.SelectedIndex = 0; return c; }
    private static string Etiqueta(string campo) => campo switch { "idLaboratorio" => "Laboratorio", "numEmpleado" => "N.º empleado", "CostoDevolucion" => "Costo devolución", _ => campo };
}
