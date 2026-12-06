using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp.Modulos.Entrenadores;

/// <summary>
/// Catálogo de entrenadores.  Elaboró: Aguilar Corrales Jesús Antonio
/// Usa: sp_Entrenador_Consultar (vista vw_Entrenadores) y sp_Entrenador_Eliminar
/// (el DELETE pasa por el trigger INSTEAD OF tr_Entrenador_EvitarBorrado y el trigger
/// tr_Entrenador_EvitarBaja impide dar de baja a quien tiene socios activos).
/// </summary>
public class UcEntrenadores : UcModulo
{
    readonly TextBox txtBuscar;
    readonly CheckBox chkActivos = new() { Text = "Solo activos", AutoSize = true };

    public UcEntrenadores() : base("Entrenadores", "Personal del gimnasio, su especialidad, horario y socios que atiende")
    {
        txtBuscar = AgregarBuscador("Buscar por nombre o especialidad", 240);
        AgregarBoton("Buscar", Recargar, ancho: 90);
        AgregarBoton("+ Nuevo entrenador", Nuevo, true, 170);
        AgregarBoton("Editar", Editar, ancho: 90);
        AgregarBoton("Dar de baja", Baja, ancho: 110);
        AgregarControl(chkActivos);
        chkActivos.CheckedChanged += (s, e) => Recargar();
        Ui.ColorEstado(Grid, "estatus");
    }

    protected override void Cargar()
    {
        var dt = Db.Sp("sp_Entrenador_Consultar", "@buscar", txtBuscar.Text.Trim(), "@solo_activos", chkActivos.Checked);
        Grid.DataSource = dt;
        Ui.Columnas(Grid, new()
        {
            ["id_entrenador"] = "No.", ["nombre_completo"] = "Nombre", ["especialidad"] = "Especialidad",
            ["estatus"] = "Estatus", ["socios_activos"] = "Socios activos", ["horario"] = "Horario",
            ["telefono"] = "Teléfono", ["correo"] = "Correo", ["sueldo"] = "Sueldo", ["fecha_contratacion"] = "Contratación",
        }, "nombre", "apellido_paterno", "apellido_materno");
        LblResumen.Text = $"{dt.Rows.Count} entrenadores   ·   {dt.Select("estatus = 'Activo'").Length} activos";
    }

    int? IdSeleccionado()
    {
        var id = Ui.Seleccion(Grid, "id_entrenador");
        if (id is null) { Ui.Aviso("Selecciona un entrenador de la lista."); return null; }
        return Convert.ToInt32(id);
    }

    void Nuevo()
    {
        using var f = new FrmEntrenadorEditar(null);
        if (f.ShowDialog(this) == DialogResult.OK) Recargar();
    }

    void Editar()
    {
        if (IdSeleccionado() is not int id) return;
        using var f = new FrmEntrenadorEditar(id);
        if (f.ShowDialog(this) == DialogResult.OK) Recargar();
    }

    protected override void DobleClic() => Editar();

    void Baja()
    {
        if (IdSeleccionado() is not int id) return;
        if (!Ui.Confirmar($"¿Dar de baja a «{Ui.Seleccion(Grid, "nombre_completo")}»?\n\nSi ya tuvo socios asignados se marcará como Inactivo; si no, se eliminará."))
            return;
        var r = Db.Sp("sp_Entrenador_Eliminar", "@id_entrenador", id);
        Ui.Aviso(r.Rows[0]["resultado"].ToString() == "DESACTIVADO"
            ? "El entrenador se marcó como Inactivo (se conserva su historial de asignaciones)."
            : "El entrenador se eliminó.");
        Recargar();
    }
}
