using GimnasioApp.Comun;
using GimnasioApp.Datos;
using GimnasioApp.Modulos;
using GimnasioApp.Modulos.Entrenadores;
using GimnasioApp.Modulos.Membresias;
using GimnasioApp.Modulos.Movimientos;
using GimnasioApp.Modulos.Socios;

namespace GimnasioApp;

/// <summary>
/// Ventana principal: menú lateral y área donde se muestra cada módulo.
/// El rol Recepción solo ve Inicio, Socios, Pagos y Asignaciones.
/// </summary>
public class FrmPrincipal : Form
{
    readonly Panel contenido = new() { Dock = DockStyle.Fill, BackColor = Ui.Fondo };
    readonly FlowLayoutPanel menu = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 8, 0, 0) };
    Button? activo;
    public bool CerroSesion { get; private set; }

    public FrmPrincipal()
    {
        Text = "Sistema de Gestión de Gimnasio";
        Font = Ui.Normal;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 680);
        BackColor = Ui.Fondo;

        var lateral = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Ui.Lateral };
        var logo = new Panel { Dock = DockStyle.Top, Height = 92 };
        logo.Controls.Add(new Label { Text = "GYM", Font = new Font("Segoe UI Black", 22F), ForeColor = Color.White, Location = new Point(22, 16), AutoSize = true });
        logo.Controls.Add(new Label { Text = "Sistema de Gestión", Font = Ui.Subtitulo, ForeColor = Color.FromArgb(173, 181, 189), Location = new Point(25, 58), AutoSize = true });

        var usuario = new Panel { Dock = DockStyle.Bottom, Height = 96, Padding = new Padding(22, 10, 16, 14) };
        var salir = Ui.Boton("Cerrar sesión", false, 186);
        salir.BackColor = Ui.LateralHover;
        salir.ForeColor = Color.White;
        salir.FlatAppearance.BorderColor = Ui.LateralHover;
        salir.FlatAppearance.MouseOverBackColor = Ui.Acento;
        salir.Dock = DockStyle.Bottom;
        salir.Click += (s, e) => { CerroSesion = true; Close(); };
        usuario.Controls.Add(salir);
        usuario.Controls.Add(new Label { Text = $"{Sesion.Nombre}\n{Sesion.Rol}", ForeColor = Color.FromArgb(206, 212, 218), Font = Ui.Subtitulo, Dock = DockStyle.Fill });

        lateral.Controls.Add(menu);
        lateral.Controls.Add(usuario);
        lateral.Controls.Add(logo);

        Opcion("Inicio", () => new UcInicio(() => IrA("Pagos")));
        Opcion("Socios", () => new UcSocios());
        Opcion("Pagos", () => new UcPagos());
        Opcion("Asignaciones", () => new UcAsignaciones());
        if (Sesion.EsAdmin)
        {
            Opcion("Membresías", () => new UcMembresias());
            Opcion("Entrenadores", () => new UcEntrenadores());
            Opcion("Reportes", () => new UcReportes());
        }

        Controls.Add(contenido);
        Controls.Add(lateral);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        try { Db.SpEjecutar("sp_Socios_ActualizarEstados"); }   // vencimientos al día de hoy
        catch (Exception ex) { Ui.Error(ex); }
        IrA("Inicio");
    }

    void Opcion(string texto, Func<Control> crear)
    {
        var b = new Button
        {
            Text = "   " + texto,
            Tag = crear,
            Width = 230,
            Height = 46,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(206, 212, 218),
            BackColor = Ui.Lateral,
            Font = new Font("Segoe UI Semibold", 11F),
            Cursor = Cursors.Hand,
            Margin = new Padding(0),
            Name = texto,
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Ui.LateralHover;
        b.Click += (s, e) => Mostrar(b);
        menu.Controls.Add(b);
    }

    internal void IrA(string nombre)
    {
        if (menu.Controls[nombre] is Button b) Mostrar(b);
    }

    void Mostrar(Button b)
    {
        if (activo is not null)
        {
            activo.BackColor = Ui.Lateral;
            activo.ForeColor = Color.FromArgb(206, 212, 218);
        }
        activo = b;
        b.BackColor = Ui.Acento;
        b.ForeColor = Color.White;

        Cursor = Cursors.WaitCursor;
        contenido.SuspendLayout();
        foreach (Control c in contenido.Controls) c.Dispose();
        contenido.Controls.Clear();
        contenido.Controls.Add(((Func<Control>)b.Tag!)());
        contenido.ResumeLayout();
        Cursor = Cursors.Default;
    }
}
