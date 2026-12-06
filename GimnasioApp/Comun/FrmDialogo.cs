namespace GimnasioApp.Comun;

/// <summary>
/// Ventana base para capturar o editar un registro: los formularios de captura heredan de aquí,
/// agregan sus campos con Campo(...) y sobrescriben Guardar().
/// </summary>
public class FrmDialogo : Form
{
    protected readonly TableLayoutPanel Campos;
    readonly Label lblTitulo;
    protected readonly Button BtnGuardar;

    public FrmDialogo(string titulo, int ancho = 520)
    {
        Text = titulo;
        Font = Ui.Normal;
        BackColor = Color.White;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(24, 16, 24, 16);

        lblTitulo = new Label { Text = titulo, Font = Ui.Titulo, ForeColor = Ui.Texto, AutoSize = true, Margin = new Padding(0, 0, 0, 12) };
        Campos = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Width = ancho, Margin = new Padding(0) };
        Campos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        Campos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, ancho - 150));

        BtnGuardar = Ui.Boton("Guardar", true);
        var btnCancelar = Ui.Boton("Cancelar");
        btnCancelar.DialogResult = DialogResult.Cancel;
        BtnGuardar.Click += (s, e) =>
        {
            try
            {
                if (Guardar()) DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { Ui.Error(ex); }
        };
        AcceptButton = BtnGuardar;
        CancelButton = btnCancelar;

        var botones = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 16, 0, 0) };
        botones.Controls.Add(btnCancelar);
        botones.Controls.Add(BtnGuardar);
        btnCancelar.Margin = new Padding(0);

        var todo = new TableLayoutPanel { ColumnCount = 1, AutoSize = true, Dock = DockStyle.Fill };
        todo.Controls.Add(lblTitulo);
        todo.Controls.Add(Campos);
        todo.Controls.Add(botones);
        Controls.Add(todo);
    }

    /// <summary>Agrega una fila etiqueta + control.</summary>
    protected T Campo<T>(string etiqueta, T control) where T : Control
    {
        var lbl = new Label { Text = etiqueta, AutoSize = true, ForeColor = Ui.TextoSuave, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 8, 8) };
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 4, 0, 4);
        control.Font = Ui.Normal;
        Campos.Controls.Add(lbl);
        Campos.Controls.Add(control);
        return control;
    }

    protected static TextBox Texto(int max) => new() { MaxLength = max };

    protected static ComboBox Lista(params string[] opciones)
    {
        var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        c.Items.AddRange(opciones);
        if (opciones.Length > 0) c.SelectedIndex = 0;
        return c;
    }

    protected static bool Requerido(Control c, string nombre)
    {
        if (!string.IsNullOrWhiteSpace(c.Text)) return true;
        Ui.Aviso($"El campo «{nombre}» es obligatorio.");
        c.Focus();
        return false;
    }

    /// <summary>Lo implementa cada formulario: valida y llama al procedimiento almacenado.</summary>
    protected virtual bool Guardar() => true;
}
