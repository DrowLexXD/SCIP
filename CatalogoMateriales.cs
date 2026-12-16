namespace Gestordeprestamo;

public partial class Form2 : Form
{
    private readonly CatalogoEditor editor;
    public Form2()
    {
        InitializeComponent();
        editor = new CatalogoEditor(this, "materiales", groupBox1, dgv_Materiales, bt_Registrar, button1, bt_Habilitar,
            new() { ["clave"] = tb_ClaveMateriales, ["Nombre"] = tb_Nombre, ["categoria"] = new TextBox(),
                ["Descripcion"] = tb_Descripcion, ["CostoDevolucion"] = tb_CostoD, ["estado"] = CatalogoEditor.Opciones("Activo", "Inactivo") }, panelTop);
    }
    private void Form2_Load(object? sender, EventArgs e) { }
    private void bt_Registrar_Click(object? sender, EventArgs e) => UiOperacion.Intentar(this, () => editor.Guardar(false));
    private void button1_Click(object? sender, EventArgs e) => UiOperacion.Intentar(this, () => editor.Guardar(true));
    private void bt_Habilitar_Click(object? sender, EventArgs e) => UiOperacion.Intentar(this, editor.DarBaja);
    private void dgv_Materiales_DoubleClick(object? sender, EventArgs e) => UiOperacion.Intentar(this, editor.Seleccionar);
    private void bt_Salir_Click(object? sender, EventArgs e) => Close();
}
