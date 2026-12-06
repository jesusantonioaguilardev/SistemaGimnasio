using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp.Modulos.Movimientos;

/// <summary>
/// Asignación de entrenadores a socios.  Elaboró: Aguilar Corrales Jesús Antonio
/// Usa: sp_Asignaciones_Consultar (vista vw_Asignaciones_Detalle) y sp_Asignacion_Finalizar.
/// </summary>
public class UcAsignaciones : UcModulo
{
    readonly CheckBox chkActivas = new() { Text = "Solo activas", AutoSize = true, Checked = true };

    public UcAsignaciones() : base("Asignación de entrenadores", "Qué entrenador atiende a cada socio, en qué horario y cuántos días por semana")
    {
        AgregarBoton("+ Nueva asignación", Nueva, true, 170);
        AgregarBoton("Finalizar", Finalizar, ancho: 100);
        AgregarControl(chkActivas);
        chkActivas.CheckedChanged += (s, e) => Recargar();
        Ui.ColorEstado(Grid, "estatus");
    }

    protected override void Cargar()
    {
        var dt = Db.Sp("sp_Asignaciones_Consultar", "@solo_activas", chkActivas.Checked);
        Grid.DataSource = dt;
        Ui.Columnas(Grid, new()
        {
            ["id_asignacion"] = "No.", ["socio"] = "Socio", ["entrenador"] = "Entrenador", ["estatus"] = "Estatus",
            ["horario"] = "Horario", ["dias_semana"] = "Días/semana", ["especialidad"] = "Especialidad",
            ["fecha_asignacion"] = "Desde", ["fecha_fin"] = "Hasta",
        }, "id_socio", "id_entrenador");
        LblResumen.Text = $"{dt.Rows.Count} asignaciones";
    }

    void Nueva()
    {
        using var f = new FrmAsignacionNueva();
        if (f.ShowDialog(this) == DialogResult.OK) Recargar();
    }

    void Finalizar()
    {
        var id = Ui.Seleccion(Grid, "id_asignacion");
        if (id is null) { Ui.Aviso("Selecciona una asignación de la lista."); return; }
        if (!Ui.Confirmar($"¿Finalizar la asignación de «{Ui.Seleccion(Grid, "socio")}» con «{Ui.Seleccion(Grid, "entrenador")}»?")) return;
        Db.SpEjecutar("sp_Asignacion_Finalizar", "@id_asignacion", id);
        Recargar();
    }
}
