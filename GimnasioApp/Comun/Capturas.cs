#if DEBUG
using GimnasioApp.Datos;
using GimnasioApp.Modulos.Entrenadores;
using GimnasioApp.Modulos.Membresias;
using GimnasioApp.Modulos.Movimientos;
using GimnasioApp.Modulos.Socios;

namespace GimnasioApp.Comun;

/// <summary>
/// Solo para pruebas (compilación Debug): "GimnasioApp.exe --capturas carpeta" abre cada pantalla
/// fuera de la vista y guarda una imagen PNG de cada una.
/// </summary>
internal static class Capturas
{
    public static void Ejecutar(string carpeta)
    {
        Directory.CreateDirectory(carpeta);
        var tamano = new Size(1366, 768);

        Guardar(new FrmLogin(), carpeta, "00_login");

        var u = Db.Sp("sp_Usuario_Login", "@usuario", "admin", "@contrasena", "admin123").Rows[0];
        Sesion.IdUsuario = (int)u["id_usuario"]; Sesion.Usuario = "admin"; Sesion.Nombre = u["nombre"].ToString()!; Sesion.Rol = u["rol"].ToString()!;

        var p = new FrmPrincipal { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ShowInTaskbar = false, WindowState = FormWindowState.Normal, Size = tamano };
        p.Show();
        Application.DoEvents();
        int n = 1;
        foreach (var m in new[] { "Inicio", "Socios", "Pagos", "Asignaciones", "Membresías", "Entrenadores", "Reportes" })
        {
            p.IrA(m);
            Application.DoEvents();
            Foto(p, carpeta, $"{n++:00}_{m}");
        }
        p.Close();

        Guardar(new FrmSocioEditar(null), carpeta, "10_socio_nuevo");
        Guardar(new FrmSocioEditar(1), carpeta, "11_socio_editar");
        Guardar(new FrmSocioHistorial(1), carpeta, "12_socio_historial");
        Guardar(new FrmMembresiaEditar(2), carpeta, "13_membresia_editar");
        Guardar(new FrmEntrenadorEditar(1), carpeta, "14_entrenador_editar");
        Guardar(new FrmPagoNuevo(1), carpeta, "15_pago_nuevo");
        Guardar(new FrmAsignacionNueva(), carpeta, "16_asignacion_nueva");
    }

    static void Guardar(Form f, string carpeta, string nombre)
    {
        f.StartPosition = FormStartPosition.Manual;
        f.Location = new Point(-4000, -4000);
        f.ShowInTaskbar = false;
        f.Show();
        Application.DoEvents();
        Foto(f, carpeta, nombre);
        f.Close();
    }

    static void Foto(Form f, string carpeta, string nombre)
    {
        using var bmp = new Bitmap(f.Width, f.Height);
        f.DrawToBitmap(bmp, new Rectangle(Point.Empty, f.Size));
        bmp.Save(Path.Combine(carpeta, nombre + ".png"));
    }
}
#endif
