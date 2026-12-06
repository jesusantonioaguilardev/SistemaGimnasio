using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp.Modulos.Membresias;

/// <summary>
/// Catálogo de membresías.  Elaboró: Díaz Romero Diego Alonso
/// Usa: sp_Membresia_Consultar (con la función fn_CostoPorDia), sp_Membresia_Eliminar y la tabla HISTORIAL_PRECIOS
/// (llenada por el trigger tr_Membresia_HistorialPrecio). Al eliminar, el DELETE pasa por el trigger
/// INSTEAD OF tr_Membresia_EvitarBorrado (si ya tiene pagos solo la desactiva).
/// </summary>
public class UcMembresias : UcModulo
{
    readonly CheckBox chkActivas = new() { Text = "Solo activas", AutoSize = true };

    public UcMembresias() : base("Membresías", "Tipos de membresía que ofrece el gimnasio, su duración y su precio")
    {
        AgregarBoton("+ Nueva membresía", Nueva, true, 160);
        AgregarBoton("Editar", Editar, ancho: 90);
        AgregarBoton("Historial de precios", HistorialPrecios, ancho: 170);
        AgregarBoton("Eliminar", Eliminar, ancho: 100);
        AgregarControl(chkActivas);
        chkActivas.CheckedChanged += (s, e) => Recargar();
        Ui.ColorEstado(Grid, "estatus");
    }

    protected override void Cargar()
    {
        var dt = Db.Sp("sp_Membresia_Consultar", "@solo_activas", chkActivas.Checked);
        Grid.DataSource = dt;
        Ui.Columnas(Grid, new()
        {
            ["id_membresia"] = "No.", ["nombre"] = "Membresía", ["precio"] = "Precio",
            ["duracion_dias"] = "Duración (días)", ["costo_por_dia"] = "Costo por día", ["estatus"] = "Estatus", ["descripcion"] = "Descripción",
        });
        LblResumen.Text = $"{dt.Rows.Count} membresías   ·   {dt.Select("estatus = 'Activo'").Length} activas";
    }

    int? IdSeleccionado()
    {
        var id = Ui.Seleccion(Grid, "id_membresia");
        if (id is null) { Ui.Aviso("Selecciona una membresía de la lista."); return null; }
        return Convert.ToInt32(id);
    }

    void Nueva()
    {
        using var f = new FrmMembresiaEditar(null);
        if (f.ShowDialog(this) == DialogResult.OK) Recargar();
    }

    void Editar()
    {
        if (IdSeleccionado() is not int id) return;
        using var f = new FrmMembresiaEditar(id);
        if (f.ShowDialog(this) == DialogResult.OK) Recargar();
    }

    protected override void DobleClic() => Editar();

    void HistorialPrecios()
    {
        if (IdSeleccionado() is not int id) return;
        var dt = Db.Consulta("SELECT precio_anterior, precio_nuevo, usuario, fecha FROM HISTORIAL_PRECIOS " +
                             "WHERE id_membresia = @id ORDER BY fecha DESC", "@id", id);
        if (dt.Rows.Count == 0) { Ui.Aviso("Esta membresía no ha tenido cambios de precio."); return; }
        var lineas = dt.Rows.Cast<System.Data.DataRow>().Select(r =>
            $"{(DateTime)r["fecha"]:dd/MM/yyyy HH:mm}   {Ui.Dinero((decimal)r["precio_anterior"])}  →  {Ui.Dinero((decimal)r["precio_nuevo"])}   ({r["usuario"]})");
        Ui.Aviso($"Historial de precios de «{Ui.Seleccion(Grid, "nombre")}»:\n\n" + string.Join("\n", lineas));
    }

    void Eliminar()
    {
        if (IdSeleccionado() is not int id) return;
        if (!Ui.Confirmar($"¿Eliminar la membresía «{Ui.Seleccion(Grid, "nombre")}»?\n\nSi ya se vendió a algún socio solo se desactivará."))
            return;
        var r = Db.Sp("sp_Membresia_Eliminar", "@id_membresia", id);
        Ui.Aviso(r.Rows[0]["resultado"].ToString() == "DESACTIVADA"
            ? "La membresía ya tiene pagos registrados, por lo que se desactivó (ya no se podrá vender)."
            : "La membresía se eliminó.");
        Recargar();
    }
}
