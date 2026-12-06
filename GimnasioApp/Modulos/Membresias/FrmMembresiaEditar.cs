using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp.Modulos.Membresias;

/// <summary>
/// Alta y modificación de membresías.  Elaboró: Díaz Romero Diego Alonso
/// Usa: sp_Membresia_Insertar, sp_Membresia_Actualizar.
/// </summary>
public class FrmMembresiaEditar : FrmDialogo
{
    readonly int? id;
    readonly TextBox txtNombre = Texto(50);
    readonly TextBox txtDescripcion = new() { MaxLength = 150, Multiline = true, Height = 60 };
    readonly NumericUpDown numDias = new() { Minimum = 1, Maximum = 3650, Value = 30 };
    readonly NumericUpDown numPrecio = new() { Minimum = 0, Maximum = 999999, DecimalPlaces = 2, Increment = 50, ThousandsSeparator = true };
    readonly ComboBox cboEstatus = Lista("Activo", "Inactivo");

    public FrmMembresiaEditar(int? idMembresia) : base(idMembresia is null ? "Nueva membresía" : "Editar membresía")
    {
        id = idMembresia;
        Campo("Nombre", txtNombre);
        Campo("Descripción", txtDescripcion);
        Campo("Duración (días)", numDias);
        Campo("Precio", numPrecio);
        if (id is not null)
        {
            Campo("Estatus", cboEstatus);
            var r = Db.Consulta("SELECT * FROM MEMBRESIAS WHERE id_membresia = @id", "@id", id).Rows[0];
            txtNombre.Text = r["nombre"].ToString();
            txtDescripcion.Text = r["descripcion"].ToString();
            numDias.Value = Convert.ToDecimal(r["duracion_dias"]);
            numPrecio.Value = (decimal)r["precio"];
            cboEstatus.SelectedItem = r["estatus"].ToString();
        }
    }

    protected override bool Guardar()
    {
        if (!Requerido(txtNombre, "Nombre")) return false;
        if (id is null)
            Db.Sp("sp_Membresia_Insertar", "@nombre", txtNombre.Text.Trim(), "@descripcion", txtDescripcion.Text.Trim(),
                  "@duracion_dias", (int)numDias.Value, "@precio", numPrecio.Value);
        else
            Db.SpEjecutar("sp_Membresia_Actualizar", "@id_membresia", id, "@nombre", txtNombre.Text.Trim(),
                  "@descripcion", txtDescripcion.Text.Trim(), "@duracion_dias", (int)numDias.Value,
                  "@precio", numPrecio.Value, "@estatus", cboEstatus.SelectedItem!.ToString());
        return true;
    }
}
