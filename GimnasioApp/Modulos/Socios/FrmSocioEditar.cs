using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp.Modulos.Socios;

/// <summary>
/// Alta y modificación de socios.  Elaboró: Aguirre Franco Jesús Antonio
/// Usa: sp_Socio_Insertar, sp_Socio_Actualizar (el nombre se formatea con fn_FormatoNombre).
/// </summary>
public class FrmSocioEditar : FrmDialogo
{
    readonly int? id;
    readonly TextBox txtNombre = Texto(35), txtDireccion = Texto(25), txtTelefono = Texto(12), txtCorreo = Texto(35);
    readonly ComboBox cboEstado = Lista("Vigente", "Vencida", "Cancelada");

    public FrmSocioEditar(int? idSocio) : base(idSocio is null ? "Nuevo socio" : "Editar socio")
    {
        id = idSocio;
        Campo("Nombre completo", txtNombre);
        Campo("Dirección", txtDireccion);
        Campo("Teléfono", txtTelefono);
        Campo("Correo", txtCorreo);
        if (id is not null)
        {
            Campo("Estado", cboEstado);
            var r = Db.Consulta("SELECT * FROM SOCIO WHERE id_socio = @id", "@id", id).Rows[0];
            txtNombre.Text = r["nombre"].ToString();
            txtDireccion.Text = r["direccion"].ToString();
            txtTelefono.Text = r["telefono"].ToString();
            txtCorreo.Text = r["correo"].ToString();
            cboEstado.SelectedItem = r["estado"].ToString();
        }
        else
        {
            var nota = new Label
            {
                Text = "El socio se registra con estado «Vencida» y pasa a «Vigente» al registrar su primer pago.",
                ForeColor = Ui.TextoSuave, AutoSize = true, MaximumSize = new Size(360, 0),
            };
            Campo("", nota);
        }
    }

    protected override bool Guardar()
    {
        if (!Requerido(txtNombre, "Nombre completo") || !Requerido(txtTelefono, "Teléfono") || !Requerido(txtCorreo, "Correo"))
            return false;
        if (!Ui.TelefonoValido(txtTelefono.Text.Trim())) { Ui.Aviso("El teléfono debe tener de 10 a 12 dígitos, sin espacios ni guiones."); return false; }
        if (!Ui.CorreoValido(txtCorreo.Text.Trim())) { Ui.Aviso("Escribe un correo electrónico válido."); return false; }

        if (id is null)
            Db.Sp("sp_Socio_Insertar", "@nombre", txtNombre.Text.Trim(), "@direccion", txtDireccion.Text.Trim(),
                  "@telefono", txtTelefono.Text.Trim(), "@correo", txtCorreo.Text.Trim());
        else
            Db.SpEjecutar("sp_Socio_Actualizar", "@id_socio", id, "@nombre", txtNombre.Text.Trim(),
                  "@direccion", txtDireccion.Text.Trim(), "@telefono", txtTelefono.Text.Trim(),
                  "@correo", txtCorreo.Text.Trim(), "@estado", cboEstado.SelectedItem!.ToString());
        return true;
    }
}
