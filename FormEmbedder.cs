namespace Gestordeprestamo;

internal sealed class FormEmbedder : UserControl
{
    public FormEmbedder(Form form)
    {
        Dock = DockStyle.Fill;
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        Controls.Add(form);
        form.Show();
    }
}
