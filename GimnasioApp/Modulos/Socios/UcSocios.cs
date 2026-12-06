using GimnasioApp.Comun;
using GimnasioApp.Datos;
using GimnasioApp.Modulos.Movimientos;

namespace GimnasioApp.Modulos.Socios;

/// <summary>
/// Catálogo de socios.  Elaboró: Aguirre Franco Jesús Antonio
/// Usa: sp_Socio_Consultar (vista vw_Socios), sp_Socio_Eliminar y la tabla BITACORA_SOCIO.
/// </summary>
public class UcSocios : UcModulo
{
    readonly TextBox txtBuscar;

    public UcSocios() : base("Socios", "Alta, consulta y modificación de los socios del gimnasio")
    {
        txtBuscar = AgregarBuscador("Buscar por nombre, correo, teléfono o número");
        AgregarBoton("Buscar", Recargar, ancho: 90);
        AgregarBoton("+ Nuevo socio", Nuevo, true, 140);
        AgregarBoton("Editar", Editar, ancho: 90);
        AgregarBoton("Registrar pago", RegistrarPago, ancho: 140);
        AgregarBoton("Historial", Historial, ancho: 100);
        AgregarBoton("Dar de baja", Baja, ancho: 110);
        Ui.ColorEstado(Grid, "estado");
    }

    protected override void Cargar()
    {
        var dt = Db.Sp("sp_Socio_Consultar", "@buscar", txtBuscar.Text.Trim());
        Grid.DataSource = dt;
        Ui.Columnas(Grid, new()
        {
            ["id_socio"] = "No.", ["nombre"] = "Nombre", ["estado"] = "Estado", ["ultimo_vencimiento"] = "Vence",
            ["dias_restantes"] = "Días restantes", ["telefono"] = "Teléfono", ["correo"] = "Correo",
            ["fecha_reg"] = "Registro", ["total_pagado"] = "Total pagado", ["direccion"] = "Dirección",
        }, "direccion");
        int vig = dt.Select("estado = 'Vigente'").Length, ven = dt.Select("estado = 'Vencida'").Length;
        LblResumen.Text = $"{dt.Rows.Count} socios   ·   {vig} vigentes   ·   {ven} con membresía vencida";
    }

    int? IdSeleccionado()
    {
        var id = Ui.Seleccion(Grid, "id_socio");
        if (id is null) { Ui.Aviso("Selecciona un socio de la lista."); return null; }
        return Convert.ToInt32(id);
    }

    void Nuevo()
    {
        using var f = new FrmSocioEditar(null);
        if (f.ShowDialog(this) == DialogResult.OK) Recargar();
    }

    void Editar()
    {
        if (IdSeleccionado() is not int id) return;
        using var f = new FrmSocioEditar(id);
        if (f.ShowDialog(this) == DialogResult.OK) Recargar();
    }

    protected override void DobleClic() => Editar();

    void RegistrarPago()
    {
        if (IdSeleccionado() is not int id) return;
        using var f = new FrmPagoNuevo(id);
        if (f.ShowDialog(this) == DialogResult.OK) Recargar();
    }

    void Historial()
    {
        if (IdSeleccionado() is not int id) return;
        using var f = new FrmSocioHistorial(id);
        f.ShowDialog(this);
    }

    void Baja()
    {
        if (IdSeleccionado() is not int id) return;
        var nombre = Ui.Seleccion(Grid, "nombre");
        if (!Ui.Confirmar($"¿Dar de baja al socio «{nombre}»?\n\nSi tiene pagos registrados se marcará como Cancelado para conservar su historial; si no, se eliminará."))
            return;
        var r = Db.Sp("sp_Socio_Eliminar", "@id_socio", id);
        Ui.Aviso(r.Rows[0]["resultado"].ToString() == "CANCELADO"
            ? "El socio tenía pagos registrados, por lo que se marcó como Cancelado y se finalizaron sus asignaciones."
            : "El socio se eliminó.");
        Recargar();
    }
}
