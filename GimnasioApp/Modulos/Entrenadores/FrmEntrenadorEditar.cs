using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp.Modulos.Entrenadores;

/// <summary>
/// Alta y modificación de entrenadores.  Elaboró: Aguilar Corrales Jesús Antonio
/// Usa: sp_Entrenador_Insertar, sp_Entrenador_Actualizar.
/// </summary>
public class FrmEntrenadorEditar : FrmDialogo
{
    readonly int? id;
    readonly TextBox txtNombre = Texto(50), txtPaterno = Texto(50), txtMaterno = Texto(50), txtTelefono = Texto(15),
                     txtCorreo = Texto(100), txtHorario = Texto(30);
    readonly ComboBox cboEspecialidad = new() { DropDownStyle = ComboBoxStyle.DropDown, MaxLength = 50 };
    readonly NumericUpDown numSueldo = new() { Minimum = 1, Maximum = 999999, DecimalPlaces = 2, Increment = 500, ThousandsSeparator = true, Value = 9000 };
    readonly ComboBox cboEstatus = Lista("Activo", "Inactivo");

    public FrmEntrenadorEditar(int? idEntrenador) : base(idEntrenador is null ? "Nuevo entrenador" : "Editar entrenador")
    {
        id = idEntrenador;
        cboEspecialidad.Items.AddRange(new object[] { "Musculación", "Crossfit", "Funcional", "Yoga", "Cardio", "Spinning", "Box", "Pilates" });
        txtHorario.PlaceholderText = "Ej. Lun-Vie 08:00-14:00";
        Campo("Nombre(s)", txtNombre);
        Campo("Apellido paterno", txtPaterno);
        Campo("Apellido materno", txtMaterno);
        Campo("Teléfono", txtTelefono);
        Campo("Correo", txtCorreo);
        Campo("Especialidad", cboEspecialidad);
        Campo("Horario", txtHorario);
        Campo("Sueldo mensual", numSueldo);
        if (id is not null)
        {
            Campo("Estatus", cboEstatus);
            var r = Db.Consulta("SELECT * FROM ENTRENADORES WHERE id_entrenador = @id", "@id", id).Rows[0];
            txtNombre.Text = r["nombre"].ToString();
            txtPaterno.Text = r["apellido_paterno"].ToString();
            txtMaterno.Text = r["apellido_materno"].ToString();
            txtTelefono.Text = r["telefono"].ToString();
            txtCorreo.Text = r["correo"].ToString();
            cboEspecialidad.Text = r["especialidad"].ToString();
            txtHorario.Text = r["horario"].ToString();
            numSueldo.Value = (decimal)r["sueldo"];
            cboEstatus.SelectedItem = r["estatus"].ToString();
        }
    }

    protected override bool Guardar()
    {
        if (!Requerido(txtNombre, "Nombre(s)") || !Requerido(txtPaterno, "Apellido paterno") || !Requerido(txtTelefono, "Teléfono")
            || !Requerido(txtCorreo, "Correo") || !Requerido(cboEspecialidad, "Especialidad") || !Requerido(txtHorario, "Horario"))
            return false;
        if (!Ui.TelefonoValido(txtTelefono.Text.Trim())) { Ui.Aviso("El teléfono debe tener de 10 a 12 dígitos, sin espacios ni guiones."); return false; }
        if (!Ui.CorreoValido(txtCorreo.Text.Trim())) { Ui.Aviso("Escribe un correo electrónico válido."); return false; }

        object?[] p =
        {
            "@nombre", txtNombre.Text.Trim(), "@apellido_paterno", txtPaterno.Text.Trim(), "@apellido_materno", txtMaterno.Text.Trim(),
            "@telefono", txtTelefono.Text.Trim(), "@correo", txtCorreo.Text.Trim(), "@especialidad", cboEspecialidad.Text.Trim(),
            "@horario", txtHorario.Text.Trim(), "@sueldo", numSueldo.Value,
        };
        if (id is null)
            Db.Sp("sp_Entrenador_Insertar", p);
        else
            Db.SpEjecutar("sp_Entrenador_Actualizar", p.Concat(new object?[] { "@id_entrenador", id, "@estatus", cboEstatus.SelectedItem!.ToString() }).ToArray());
        return true;
    }
}
