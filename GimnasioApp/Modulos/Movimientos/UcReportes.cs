using System.Data;
using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp.Modulos.Movimientos;

/// <summary>
/// Reportes del gimnasio.  Elaboró: Aguilar Corrales Jesús Antonio
/// Usa: sp_Reporte_Ingresos, vista vw_Ingresos_Mensuales, BITACORA_SOCIO y HISTORIAL_PRECIOS.
/// </summary>
public class UcReportes : UserControl
{
    readonly DateTimePicker dtpDesde = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    readonly DateTimePicker dtpHasta = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    readonly DataGridView gMembresia = new(), gMetodo = new(), gMensual = new(), gBitacora = new(), gPrecios = new();
    readonly Label lblTotal = new() { AutoSize = true, Font = Ui.Titulo, ForeColor = Ui.Acento, Margin = new Padding(0, 0, 0, 6) };

    public UcReportes()
    {
        Dock = DockStyle.Fill;
        BackColor = Ui.Fondo;
        Font = Ui.Normal;
        Padding = new Padding(28, 20, 28, 20);

        var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(14, 6) };
        tabs.TabPages.Add(PestanaPeriodo());
        tabs.TabPages.Add(Pestana("Ingresos por mes", gMensual));
        tabs.TabPages.Add(Pestana("Bitácora de socios", gBitacora));
        tabs.TabPages.Add(Pestana("Historial de precios", gPrecios));

        Controls.Add(tabs);
        Controls.Add(new Label { Text = "Ingresos y bitácoras del sistema", Font = Ui.Subtitulo, ForeColor = Ui.TextoSuave, Dock = DockStyle.Top, Height = 28 });
        Controls.Add(new Label { Text = "Reportes", Font = Ui.Titulo, ForeColor = Ui.Texto, Dock = DockStyle.Top, Height = 34 });
    }

    TabPage PestanaPeriodo()
    {
        dtpDesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
        dtpHasta.Value = DateTime.Today;
        var filtro = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, WrapContents = false };
        filtro.Controls.Add(new Label { Text = "Del", AutoSize = true, ForeColor = Ui.TextoSuave, Margin = new Padding(0, 9, 6, 0) });
        filtro.Controls.Add(dtpDesde);
        filtro.Controls.Add(new Label { Text = "al", AutoSize = true, ForeColor = Ui.TextoSuave, Margin = new Padding(8, 9, 6, 0) });
        filtro.Controls.Add(dtpHasta);
        var btn = Ui.Boton("Generar", true, 100);
        btn.Margin = new Padding(12, 2, 0, 0);
        btn.Click += (s, e) => CargarPeriodo();
        filtro.Controls.Add(btn);

        Ui.EstiloGrid(gMembresia);
        Ui.EstiloGrid(gMetodo);
        var tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tabla.Controls.Add(new Label { Text = "Por membresía", Font = Ui.Negrita, ForeColor = Ui.TextoSuave, AutoSize = true }, 0, 0);
        tabla.Controls.Add(new Label { Text = "Por método de pago", Font = Ui.Negrita, ForeColor = Ui.TextoSuave, AutoSize = true }, 1, 0);
        tabla.Controls.Add(gMembresia, 0, 1);
        tabla.Controls.Add(gMetodo, 1, 1);
        gMembresia.Margin = new Padding(0, 0, 10, 0);

        var p = new TabPage("Ingresos por periodo") { BackColor = Color.White, Padding = new Padding(12) };
        p.Controls.Add(tabla);
        p.Controls.Add(lblTotal);
        lblTotal.Dock = DockStyle.Top;
        lblTotal.AutoSize = false;
        lblTotal.Height = 46;
        p.Controls.Add(filtro);
        return p;
    }

    static TabPage Pestana(string titulo, DataGridView g)
    {
        Ui.EstiloGrid(g);
        var p = new TabPage(titulo) { BackColor = Color.White, Padding = new Padding(12) };
        p.Controls.Add(g);
        return p;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            CargarPeriodo();
            gMensual.DataSource = Db.Consulta("SELECT anio, mes, numero_pagos, total FROM vw_Ingresos_Mensuales ORDER BY anio DESC, mes DESC");
            Ui.Columnas(gMensual, new() { ["anio"] = "Año", ["mes"] = "Mes", ["numero_pagos"] = "Pagos", ["total"] = "Total" });
            gBitacora.DataSource = Db.Consulta(
                "SELECT B.fecha, B.accion, B.id_socio, ISNULL(S.nombre, '(eliminado)') AS socio, B.detalle, B.usuario, B.terminal " +
                "FROM BITACORA_SOCIO AS B LEFT JOIN SOCIO AS S ON B.id_socio = S.id_socio ORDER BY B.fecha DESC");
            Ui.Columnas(gBitacora, new()
            {
                ["fecha"] = "Fecha", ["accion"] = "Acción", ["id_socio"] = "No. socio", ["socio"] = "Socio",
                ["detalle"] = "Detalle", ["usuario"] = "Usuario", ["terminal"] = "Terminal",
            });
            gBitacora.Columns["fecha"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            gPrecios.DataSource = Db.Consulta(
                "SELECT H.fecha, M.nombre AS membresia, H.precio_anterior, H.precio_nuevo, H.usuario " +
                "FROM HISTORIAL_PRECIOS AS H INNER JOIN MEMBRESIAS AS M ON H.id_membresia = M.id_membresia ORDER BY H.fecha DESC");
            Ui.Columnas(gPrecios, new()
            {
                ["fecha"] = "Fecha", ["membresia"] = "Membresía", ["precio_anterior"] = "Precio anterior",
                ["precio_nuevo"] = "Precio nuevo", ["usuario"] = "Usuario",
            });
            gPrecios.Columns["fecha"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    void CargarPeriodo()
    {
        try
        {
            var ds = Db.SpVarios("sp_Reporte_Ingresos", "@desde", dtpDesde.Value.Date, "@hasta", dtpHasta.Value.Date);
            gMembresia.DataSource = ds.Tables[0];
            gMetodo.DataSource = ds.Tables[1];
            var titulos = new Dictionary<string, string> { ["membresia"] = "Membresía", ["metodo_pago"] = "Método", ["pagos"] = "Pagos", ["total"] = "Total" };
            Ui.Columnas(gMembresia, titulos);
            Ui.Columnas(gMetodo, titulos);
            decimal total = ds.Tables[0].AsEnumerable().Sum(r => r.Field<decimal>("total"));
            lblTotal.Text = $"Total cobrado en el periodo: {Ui.Dinero(total)}";
        }
        catch (Exception ex) { Ui.Error(ex); }
    }
}
