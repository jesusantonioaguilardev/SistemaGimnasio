namespace GimnasioApp.Comun;

/// <summary>
/// Base de cada módulo (Socios, Pagos, ...): título, barra de herramientas y una tabla.
/// Cada módulo agrega sus botones con AgregarBoton y carga los datos en Cargar().
/// </summary>
public class UcModulo : UserControl
{
    protected readonly DataGridView Grid = new();
    protected readonly FlowLayoutPanel Barra;
    protected readonly Label LblResumen;
    readonly Label lblTitulo, lblSub;

    public UcModulo(string titulo, string subtitulo)
    {
        Dock = DockStyle.Fill;
        BackColor = Ui.Fondo;
        Padding = new Padding(28, 20, 28, 20);
        Font = Ui.Normal;

        lblTitulo = new Label { Text = titulo, Font = Ui.Titulo, ForeColor = Ui.Texto, AutoSize = true, Dock = DockStyle.Top };
        lblSub = new Label { Text = subtitulo, Font = Ui.Subtitulo, ForeColor = Ui.TextoSuave, AutoSize = true, Dock = DockStyle.Top, Padding = new Padding(2, 2, 0, 12) };

        Barra = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Padding = new Padding(0, 0, 0, 6) };

        Ui.EstiloGrid(Grid);
        Grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) DobleClic(); };

        LblResumen = new Label { Dock = DockStyle.Bottom, Height = 30, ForeColor = Ui.TextoSuave, TextAlign = ContentAlignment.MiddleLeft };

        var tarjeta = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(1) };
        tarjeta.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, tarjeta.ClientRectangle, Ui.Borde, ButtonBorderStyle.Solid);
        tarjeta.Controls.Add(Grid);

        Controls.Add(tarjeta);
        Controls.Add(LblResumen);
        Controls.Add(Barra);
        Controls.Add(lblSub);
        Controls.Add(lblTitulo);
    }

    protected Button AgregarBoton(string texto, Action accion, bool principal = false, int ancho = 120)
    {
        var b = Ui.Boton(texto, principal, ancho);
        b.Margin = new Padding(0, 0, 8, 6);
        b.Click += (s, e) =>
        {
            try { accion(); }
            catch (Exception ex) { Ui.Error(ex); }
        };
        Barra.Controls.Add(b);
        return b;
    }

    protected TextBox AgregarBuscador(string marcaAgua, int ancho = 260)
    {
        var t = new TextBox { Width = ancho, PlaceholderText = marcaAgua, Font = new Font("Segoe UI", 11F), Margin = new Padding(0, 3, 8, 6) };
        t.KeyDown += (s, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            Recargar();
        };
        Barra.Controls.Add(t);
        return t;
    }

    protected void AgregarControl(Control c)
    {
        c.Margin = new Padding(0, 6, 10, 0);
        Barra.Controls.Add(c);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Recargar();
    }

    public void Recargar()
    {
        try { Cargar(); }
        catch (Exception ex) { Ui.Error(ex); }
    }

    protected virtual void Cargar() { }
    protected virtual void DobleClic() { }
}
