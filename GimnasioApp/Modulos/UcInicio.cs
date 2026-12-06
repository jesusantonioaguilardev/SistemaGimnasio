using GimnasioApp.Comun;
using GimnasioApp.Datos;
using GimnasioApp.Modulos.Movimientos;

namespace GimnasioApp.Modulos;

/// <summary>
/// Pantalla de inicio con los indicadores del día.  Elaboró: Aguilar Corrales Jesús Antonio (integración)
/// Usa: vistas vw_Socios, vw_Ingresos_Mensuales y vw_Entrenadores.
/// </summary>
public class UcInicio : UserControl
{
    readonly TableLayoutPanel tarjetas = new() { Dock = DockStyle.Top, Height = 124, ColumnCount = 5, RowCount = 1 };
    readonly Label lblVacio = new() { Text = "Nadie tiene la membresía por vencer en los próximos 7 días.", ForeColor = Ui.TextoSuave, AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.White, Visible = false };
    readonly DataGridView grid = new();
    readonly Action irAPagos;

    public UcInicio(Action irAPagos)
    {
        this.irAPagos = irAPagos;
        Dock = DockStyle.Fill;
        BackColor = Ui.Fondo;
        Font = Ui.Normal;
        Padding = new Padding(28, 20, 28, 20);

        Ui.EstiloGrid(grid);
        for (int i = 0; i < 5; i++) tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        tarjetas.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Ui.ColorEstado(grid, "estado");
        var marco = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(1) };
        marco.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, marco.ClientRectangle, Ui.Borde, ButtonBorderStyle.Solid);
        marco.Controls.Add(lblVacio);
        marco.Controls.Add(grid);

        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, WrapContents = false, Padding = new Padding(0, 8, 0, 4) };
        barra.Controls.Add(new Label { Text = "Membresías que vencen en los próximos 7 días", Font = Ui.Negrita, ForeColor = Ui.Texto, AutoSize = true, Margin = new Padding(0, 8, 16, 0) });
        var btnPago = Ui.Boton("Registrar pago al seleccionado", true, 200);
        btnPago.Click += (s, e) => PagarSeleccionado();
        barra.Controls.Add(btnPago);

        Controls.Add(marco);
        Controls.Add(barra);
        Controls.Add(tarjetas);
        Controls.Add(new Label { Text = $"Hoy es {DateTime.Today:dddd d 'de' MMMM 'de' yyyy}", Font = Ui.Subtitulo, ForeColor = Ui.TextoSuave, Dock = DockStyle.Top, Height = 30 });
        Controls.Add(new Label { Text = $"Hola, {Sesion.Nombre}", Font = Ui.Titulo, ForeColor = Ui.Texto, Dock = DockStyle.Top, Height = 34 });
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Cargar();
    }

    void Cargar()
    {
        try
        {
            tarjetas.Controls.Clear();
            int vigentes = Convert.ToInt32(Db.Escalar("SELECT COUNT(*) FROM vw_Socios WHERE estado = 'Vigente'"));
            int vencidos = Convert.ToInt32(Db.Escalar("SELECT COUNT(*) FROM vw_Socios WHERE estado = 'Vencida'"));
            int porVencer = Convert.ToInt32(Db.Escalar("SELECT COUNT(*) FROM vw_Socios WHERE estado = 'Vigente' AND dias_restantes <= 7"));
            decimal ingresos = Convert.ToDecimal(Db.Escalar(
                "SELECT ISNULL(SUM(total), 0) FROM vw_Ingresos_Mensuales WHERE anio = YEAR(GETDATE()) AND mes = MONTH(GETDATE())"));
            int entrenadores = Convert.ToInt32(Db.Escalar("SELECT COUNT(*) FROM vw_Entrenadores WHERE estatus = 'Activo'"));

            tarjetas.Controls.Add(Tarjeta("Socios vigentes", vigentes.ToString(), Ui.Verde));
            tarjetas.Controls.Add(Tarjeta("Por vencer (7 días)", porVencer.ToString(), Ui.Ambar));
            tarjetas.Controls.Add(Tarjeta("Vencidas", vencidos.ToString(), Ui.Rojo));
            tarjetas.Controls.Add(Tarjeta("Ingresos del mes", Ui.Dinero(ingresos), Ui.Acento));
            tarjetas.Controls.Add(Tarjeta("Entrenadores", entrenadores.ToString(), Ui.Lateral));

            grid.DataSource = Db.Consulta(
                "SELECT id_socio, nombre, telefono, correo, ultimo_vencimiento, dias_restantes, estado FROM vw_Socios " +
                "WHERE estado = 'Vigente' AND dias_restantes <= 7 ORDER BY dias_restantes, nombre");
            Ui.Columnas(grid, new()
            {
                ["id_socio"] = "No.", ["nombre"] = "Socio", ["dias_restantes"] = "Días restantes", ["ultimo_vencimiento"] = "Vence",
                ["telefono"] = "Teléfono", ["correo"] = "Correo", ["estado"] = "Estado",
            });
            lblVacio.Visible = grid.Rows.Count == 0;
            if (lblVacio.Visible) lblVacio.BringToFront();
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    static Panel Tarjeta(string titulo, string valor, Color color)
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 12, 12) };
        p.Paint += (s, e) =>
        {
            ControlPaint.DrawBorder(e.Graphics, p.ClientRectangle, Ui.Borde, ButtonBorderStyle.Solid);
            using var b = new SolidBrush(color);
            e.Graphics.FillRectangle(b, 0, 0, 5, p.Height);
        };
        p.Controls.Add(new Label { Text = valor, Font = new Font("Segoe UI Semibold", 18F), ForeColor = color, Location = new Point(16, 38), AutoSize = true });
        p.Controls.Add(new Label { Text = titulo, Font = Ui.Subtitulo, ForeColor = Ui.TextoSuave, Location = new Point(18, 14), AutoSize = true });
        return p;
    }

    void PagarSeleccionado()
    {
        var id = Ui.Seleccion(grid, "id_socio");
        if (id is null) { irAPagos(); return; }
        using var f = new FrmPagoNuevo(Convert.ToInt32(id));
        if (f.ShowDialog(this) == DialogResult.OK) Cargar();
    }
}
