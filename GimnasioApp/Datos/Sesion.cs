namespace GimnasioApp.Datos;

/// <summary>Usuario que inició sesión (lo llena FrmLogin con sp_Usuario_Login).</summary>
public static class Sesion
{
    public static int IdUsuario { get; set; }
    public static string Usuario { get; set; } = "";
    public static string Nombre { get; set; } = "";
    public static string Rol { get; set; } = "";
    public static bool EsAdmin => Rol == "Administrador";
}
