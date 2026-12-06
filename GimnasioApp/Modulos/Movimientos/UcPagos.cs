using System.Data;
using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp.Modulos.Movimientos;

/// <summary>
/// Movimiento de pagos.  Elaboró: Aguilar Corrales Jesús Antonio
/// Usa: sp_Pagos_Consultar (vista vw_Pagos_Detalle) y sp_Pago_Eliminar (transacción; el trigger
/// tr_Pago_ActualizarEstadoSocio recalcula el estado del socio).
/// </summary>
public class UcPagos : UcModulo
{
    readonly DateTimePicker dtpDesde = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    readonly DateTimePicker dtpHasta = new() { Format = DateTimePickerFormat.Short, Width = 120 };

    public UcPagos() : base("Pagos", "Cobro de membresías e historial de pagos")
    {
        dtpDesde.Value = DateTime.Today.AddDays(-30);
        dtpHasta.Value = DateTime.Today;
        AgregarControl(new Label { Text = "Del", AutoSize = true, ForeColor = Ui.TextoSuave, Margin = new Padding(0, 9, 6, 0) });
        AgregarControl(dtpDesde);
        AgregarControl(new Label { Text = "al", AutoSize = true, ForeColor = Ui.TextoSuave, Margin = new Padding(0, 9, 6, 0) });
        AgregarControl(dtpHasta);
        AgregarBoton("Filtrar", Recargar, ancho: 90);
        AgregarBoton("+ Registrar pago", Nuevo, true, 160);
        if (Sesion.EsAdmin) AgregarBoton("Cancelar pago", Eliminar, ancho: 130);
    }

    protected override void Cargar()
    {
        var dt = Db.Sp("sp_Pagos_Consultar", "@desde", dtpDesde.Value.Date, "@hasta", dtpHasta.Value.Date);
        Grid.DataSource = dt;
        Ui.Columnas(Grid, new()
        {
            ["id_pago"] = "Folio", ["socio"] = "Socio", ["membresia"] = "Membresía", ["monto"] = "Monto",
            ["fecha_pago"] = "Fecha de pago", ["fecha_inicio"] = "Inicio", ["fecha_vencimiento"] = "Vence",
            ["metodo_pago"] = "Método", ["observaciones"] = "Observaciones",
        }, "id_socio", "id_membresia");
        decimal total = dt.AsEnumerable().Sum(r => r.Field<decimal>("monto"));
        LblResumen.Text = $"{dt.Rows.Count} pagos en el periodo   ·   Total cobrado: {Ui.Dinero(total)}";
    }

    void Nuevo()
    {
        using var f = new FrmPagoNuevo();
        if (f.ShowDialog(this) == DialogResult.OK) Recargar();
    }

    void Eliminar()
    {
        var id = Ui.Seleccion(Grid, "id_pago");
        if (id is null) { Ui.Aviso("Selecciona un pago de la lista."); return; }
        if (!Ui.Confirmar($"¿Cancelar el pago con folio {id} de «{Ui.Seleccion(Grid, "socio")}» por {Ui.Dinero((decimal)Ui.Seleccion(Grid, "monto")!)}?\n\n" +
                          "El pago se eliminará y el estado del socio se recalculará."))
            return;
        Db.SpEjecutar("sp_Pago_Eliminar", "@id_pago", id);
        Recargar();
    }
}
