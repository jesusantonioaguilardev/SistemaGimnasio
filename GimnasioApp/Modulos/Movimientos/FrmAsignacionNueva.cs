using System.Data;
using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp.Modulos.Movimientos;

/// <summary>
/// Nueva asignación de entrenador.  Elaboró: Aguilar Corrales Jesús Antonio
/// Usa: vistas vw_Socios y vw_Entrenadores y sp_Asignacion_Registrar (transacción; el trigger
/// tr_Asignacion_Validar revisa que el socio esté vigente y el entrenador activo).
/// </summary>
public class FrmAsignacionNueva : FrmDialogo
{
    readonly ComboBox cboSocio = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly ComboBox cboEntrenador = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly TextBox txtHorario = Texto(30);
    readonly NumericUpDown numDias = new() { Minimum = 1, Maximum = 7, Value = 3 };

    public FrmAsignacionNueva() : base("Nueva asignación de entrenador")
    {
        var socios = Db.Consulta("SELECT id_socio, nombre FROM vw_Socios WHERE estado = 'Vigente' ORDER BY nombre");
        var entrenadores = Db.Consulta(
            "SELECT id_entrenador, nombre_completo + '  —  ' + especialidad + '  (' + CAST(socios_activos AS VARCHAR) + ' socios)' AS texto " +
            "FROM vw_Entrenadores WHERE estatus = 'Activo' ORDER BY nombre_completo");
        cboSocio.DataSource = socios;
        cboSocio.DisplayMember = "nombre";
        cboSocio.ValueMember = "id_socio";
        cboEntrenador.DataSource = entrenadores;
        cboEntrenador.DisplayMember = "texto";
        cboEntrenador.ValueMember = "id_entrenador";
        txtHorario.PlaceholderText = "Ej. 18:00-19:00";

        Campo("Socio (vigente)", cboSocio);
        Campo("Entrenador", cboEntrenador);
        Campo("Horario", txtHorario);
        Campo("Días por semana", numDias);
    }

    protected override bool Guardar()
    {
        if (cboSocio.SelectedValue is null || cboEntrenador.SelectedValue is null) { Ui.Aviso("Selecciona el socio y el entrenador."); return false; }
        if (!Requerido(txtHorario, "Horario")) return false;
        Db.Sp("sp_Asignacion_Registrar", "@id_socio", cboSocio.SelectedValue, "@id_entrenador", cboEntrenador.SelectedValue,
              "@horario", txtHorario.Text.Trim(), "@dias_semana", (byte)numDias.Value);
        return true;
    }
}
