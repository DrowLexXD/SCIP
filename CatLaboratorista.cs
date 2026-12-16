namespace Gestordeprestamo;

public partial class CatLaboratorista : Form
{
    public CatLaboratorista() : this(false) { }
    protected CatLaboratorista(bool alumnos)
    {
        InitializeComponent();
        Dictionary<string, Control> campos;
        if (alumnos)
            campos = new() { ["Matricula"] = tb_NumEmpleado, ["Nombre"] = tb_NombreLaboratorista,
                ["Carrera"] = tb_Turno, ["Grupo"] = new TextBox(), ["correo"] = tb_CorreoLaboratorista,
                ["estado"] = CatalogoEditor.Opciones("Activo", "Inactivo") };
        else
        {
            cb_IDLaboratorista.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_IDLaboratorista.DisplayMember = "Nombre"; cb_IDLaboratorista.ValueMember = "IdLaboratorio";
            cb_IDLaboratorista.DataSource = MySQLConnection.Consultar("SELECT IdLaboratorio,Nombre FROM laboratorios WHERE estado='Activo'");
            campos = new() { ["numEmpleado"] = tb_NumEmpleado, ["Nombre"] = tb_NombreLaboratorista, ["Correo"] = tb_CorreoLaboratorista,
                ["Turno"] = CatalogoEditor.Opciones("Matutino", "Vespertino"), ["idLaboratorio"] = cb_IDLaboratorista,
                ["estado"] = CatalogoEditor.Opciones("Activo", "Inactivo") };
        }
        var editor = new CatalogoEditor(this, alumnos ? "alumno" : "laboratorista", groupBox1, dgv_Laboratoristas,
            bt_Registrar, bt_Modificar, bt_Habilitar, campos, panelTop);
        bt_Registrar.Click += (_, _) => UiOperacion.Intentar(this, () => editor.Guardar(false));
        bt_Modificar.Click += (_, _) => UiOperacion.Intentar(this, () => editor.Guardar(true));
        bt_Habilitar.Click += (_, _) => UiOperacion.Intentar(this, editor.DarBaja);
    }
}

// Comparte el diseño de catálogo existente: datos, acciones, búsqueda y tabla.
public sealed class CatAlumnos : CatLaboratorista
{
    public CatAlumnos() : base(true) { }
}
