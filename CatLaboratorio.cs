namespace Gestordeprestamo;

public partial class CatLaboratorio : Form
{
    private readonly CatalogoEditor editor;
    public CatLaboratorio()
    {
        InitializeComponent();
        editor = new CatalogoEditor(this, "laboratorios", groupBox1, dgv_Laboratorios, bt_Registrar, bt_Modificar, bt_Habilitar,
            new() { ["clave"] = tb_ClaveLaboratorio, ["Nombre"] = tb_NombreLaboratorio, ["Descripcion"] = tb_DescripcionLaboratorio,
                ["ubicacion"] = new TextBox(), ["capacidad"] = new TextBox(), ["encargado"] = new TextBox(),
                ["estado"] = CatalogoEditor.Opciones("Activo", "Inactivo") }, panelTop);
    }
    private void CatLaboratorio_Load(object? sender, EventArgs e) { }
    private void bt_Registrar_Click(object? sender, EventArgs e) => UiOperacion.Intentar(this, () => editor.Guardar(false));
    private void bt_Modificar_Click(object? sender, EventArgs e) => UiOperacion.Intentar(this, () => editor.Guardar(true));
    private void bt_Habilitar_Click(object? sender, EventArgs e) => UiOperacion.Intentar(this, editor.DarBaja);
    private void dgv_Laboratorios_DoubleClick(object? sender, EventArgs e) => UiOperacion.Intentar(this, editor.Seleccionar);
    private void bt_Salir_Click(object? sender, EventArgs e) => Close();
}
