using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp.Modulos.Socios;

/// <summary>
/// Expediente de un socio: sus pagos, sus entrenadores y la bitácora de cambios.
/// Elaboró: Aguirre Franco Jesús Antonio
/// Usa: vista vw_Socios, sp_Pagos_Consultar, sp_Asignaciones_Consultar y BITACORA_SOCIO.
/// </summary>
public class FrmSocioHistorial : Form
{
    public FrmSocioHistorial(int idSocio)
    {
        var s = Db.Consulta("SELECT * FROM vw_Socios WHERE id_socio = @id", "@id", idSocio).Rows[0];
        Text = "Expediente del socio";
        Font = Ui.Normal;
        BackColor = Ui.Fondo;
        Size = new Size(980, 620);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;
        Padding = new Padding(20);

        var vence = s["ultimo_vencimiento"] is DateTime d ? d.ToString("dd/MM/yyyy") : "sin pagos";
        var nombre = new Label { Dock = DockStyle.Top, Height = 34, Font = Ui.Titulo, ForeColor = Ui.Texto, Text = s["nombre"].ToString() };
        var encabezado = new Label
        {
            Dock = DockStyle.Top, Height = 50, Font = Ui.Normal, ForeColor = Ui.TextoSuave,
            Text = $"No. {s["id_socio"]}   ·   Estado: {s["estado"]}   ·   Vence: {vence}   ·   " +
                   $"Días restantes: {s["dias_restantes"]}   ·   Total pagado: {Ui.Dinero((decimal)s["total_pagado"])}\n" +
                   $"Tel. {s["telefono"]}   ·   {s["correo"]}",
        };

        var tabs = new TabControl { Dock = DockStyle.Fill, Font = Ui.Normal, Padding = new Point(14, 6) };
        tabs.TabPages.Add(Pestana("Pagos", Db.Sp("sp_Pagos_Consultar", "@id_socio", idSocio), new()
        {
            ["id_pago"] = "Folio", ["membresia"] = "Membresía", ["fecha_pago"] = "Pago", ["fecha_inicio"] = "Inicio",
            ["fecha_vencimiento"] = "Vence", ["monto"] = "Monto", ["metodo_pago"] = "Método", ["observaciones"] = "Observaciones",
        }, "id_socio", "socio", "id_membresia"));
        tabs.TabPages.Add(Pestana("Entrenadores", Db.Sp("sp_Asignaciones_Consultar", "@id_socio", idSocio), new()
        {
            ["entrenador"] = "Entrenador", ["especialidad"] = "Especialidad", ["fecha_asignacion"] = "Desde",
            ["fecha_fin"] = "Hasta", ["horario"] = "Horario", ["dias_semana"] = "Días/semana", ["estatus"] = "Estatus",
        }, "id_asignacion", "id_socio", "socio", "id_entrenador"));
        tabs.TabPages.Add(Pestana("Bitácora de cambios",
            Db.Consulta("SELECT accion, detalle, usuario, fecha, terminal FROM BITACORA_SOCIO WHERE id_socio = @id ORDER BY fecha DESC", "@id", idSocio),
            new() { ["accion"] = "Acción", ["detalle"] = "Detalle", ["usuario"] = "Usuario", ["fecha"] = "Fecha", ["terminal"] = "Terminal" }));

        Controls.Add(tabs);
        Controls.Add(encabezado);
        Controls.Add(nombre);
    }

    static TabPage Pestana(string titulo, System.Data.DataTable datos, Dictionary<string, string> cols, params string[] ocultas)
    {
        var g = new DataGridView();
        Ui.EstiloGrid(g);
        var p = new TabPage(titulo) { Padding = new Padding(6), BackColor = Color.White };
        p.Controls.Add(g);
        g.DataBindingComplete += (s, e) =>
        {
            Ui.Columnas(g, cols, ocultas);
            foreach (DataGridViewColumn c in g.Columns)
                if (c.DataPropertyName == "fecha") c.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        };
        Ui.ColorEstado(g, "estatus");
        g.DataSource = datos;
        return p;
    }
}
