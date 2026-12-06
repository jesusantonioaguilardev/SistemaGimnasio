using System.Globalization;
using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        var cultura = CultureInfo.GetCultureInfo("es-MX");
        CultureInfo.DefaultThreadCurrentCulture = cultura;
        CultureInfo.DefaultThreadCurrentUICulture = cultura;
        Thread.CurrentThread.CurrentCulture = cultura;
        Thread.CurrentThread.CurrentUICulture = cultura;

        if (!Db.Probar(out var error))
        {
            MessageBox.Show("No se pudo conectar con la base de datos GimnasioDB.\n\n" +
                            "Verifica que SQL Server Express esté iniciado y que se haya ejecutado el script GimnasioDB.sql.\n\n" +
                            "Detalle: " + error, "Sistema de Gimnasio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

#if DEBUG
        // Solo para pruebas: GimnasioApp.exe --capturas <carpeta> guarda una imagen de cada pantalla
        if (args.Length == 2 && args[0] == "--capturas")
        {
            try { Capturas.Ejecutar(args[1]); }
            catch (Exception ex) { Directory.CreateDirectory(args[1]); File.WriteAllText(Path.Combine(args[1], "error.txt"), ex.ToString()); }
            return;
        }
#endif
        // Ciclo de sesión: al cerrar sesión se vuelve a mostrar el login
        while (true)
        {
            using (var login = new FrmLogin())
                if (login.ShowDialog() != DialogResult.OK) return;
            using var principal = new FrmPrincipal();
            Application.Run(principal);
            if (!principal.CerroSesion) return;
        }
    }
}
