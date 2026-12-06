using System.Data;
using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp.Modulos.Movimientos;

/// <summary>
/// Registro de pago de membresía.  Elaboró: Aguilar Corrales Jesús Antonio
/// Usa: vistas vw_Socios y vw_Membresias_Activas y sp_Pago_Registrar (que trabaja dentro de una
/// transacción, calcula el vencimiento con fn_CalcularVencimiento y dispara el trigger
/// tr_Pago_ActualizarEstadoSocio).
/// </summary>
public class FrmPagoNuevo : FrmDialogo
{
    readonly int? idSocioInicial;
    readonly ComboBox cboSocio = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly ComboBox cboMembresia = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly ComboBox cboMetodo = Lista("Efectivo", "Tarjeta", "Transferencia");
    readonly TextBox txtObs = Texto(100);
    readonly Label lblResumen = new() { AutoSize = true, ForeColor = Ui.Texto, Font = Ui.Negrita, MaximumSize = new Size(360, 0) };
    readonly DataTable socios, membresias;

    public FrmPagoNuevo(int? idSocio = null) : base("Registrar pago")
    {
        idSocioInicial = idSocio;
        socios = Db.Consulta("SELECT id_socio, nombre, estado, ultimo_vencimiento FROM vw_Socios WHERE estado <> 'Cancelada' ORDER BY nombre");
        membresias = Db.Consulta("SELECT id_membresia, nombre, duracion_dias, precio FROM vw_Membresias_Activas ORDER BY duracion_dias, precio");
        foreach (DataRow r in membresias.Rows)
            r["nombre"] = $"{r["nombre"]}  —  {Ui.Dinero((decimal)r["precio"])}  ({r["duracion_dias"]} días)";

        cboSocio.DataSource = socios;
        cboSocio.DisplayMember = "nombre";
        cboSocio.ValueMember = "id_socio";
        cboMembresia.DataSource = membresias;
        cboMembresia.DisplayMember = "nombre";
        cboMembresia.ValueMember = "id_membresia";

        Campo("Socio", cboSocio);
        Campo("Membresía", cboMembresia);
        Campo("Método de pago", cboMetodo);
        Campo("Observaciones", txtObs);
        Campo("", lblResumen);
        BtnGuardar.Text = "Cobrar";

        cboSocio.SelectedIndexChanged += (s, e) => Calcular();
        cboMembresia.SelectedIndexChanged += (s, e) => Calcular();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (idSocioInicial is int id) cboSocio.SelectedValue = id;
        Calcular();
    }

    /// <summary>Vista previa: misma regla que sp_Pago_Registrar (si el socio sigue vigente, la nueva
    /// membresía empieza cuando termina la actual).</summary>
    void Calcular()
    {
        if (cboSocio.SelectedItem is not DataRowView s || cboMembresia.SelectedItem is not DataRowView m)
        {
            lblResumen.Text = socios.Rows.Count == 0 ? "No hay socios disponibles." : "";
            return;
        }
        var hoy = DateTime.Today;
        var inicio = s["ultimo_vencimiento"] is DateTime ult && ult >= hoy ? ult : hoy;
        var vence = inicio.AddDays(Convert.ToInt32(m["duracion_dias"]));
        lblResumen.Text = $"Total a cobrar: {Ui.Dinero((decimal)m["precio"])}\nVigencia: {inicio:dd/MM/yyyy} al {vence:dd/MM/yyyy}" +
                          (inicio > hoy ? "\n(renovación: empieza al terminar su membresía actual)" : "");
    }

    protected override bool Guardar()
    {
        if (cboSocio.SelectedValue is null || cboMembresia.SelectedValue is null) { Ui.Aviso("Selecciona el socio y la membresía."); return false; }
        var r = Db.Sp("sp_Pago_Registrar", "@id_socio", cboSocio.SelectedValue, "@id_membresia", cboMembresia.SelectedValue,
                      "@metodo_pago", cboMetodo.SelectedItem!.ToString(), "@observaciones", txtObs.Text.Trim()).Rows[0];
        Ui.Aviso($"Pago registrado.\n\nFolio: {r["id_pago"]}\nSocio: {cboSocio.Text}\nMonto: {Ui.Dinero((decimal)r["monto"])}\n" +
                 $"Vigencia: {(DateTime)r["fecha_inicio"]:dd/MM/yyyy} al {(DateTime)r["fecha_vencimiento"]:dd/MM/yyyy}");
        return true;
    }
}
