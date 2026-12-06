using System.Data;
using Microsoft.Data.SqlClient;

namespace GimnasioApp.Datos;

/// <summary>
/// Acceso a la base de datos GimnasioDB. Todas las pantallas usan estos métodos para llamar
/// a los procedimientos almacenados y a las vistas. Los parámetros se pasan en pares
/// nombre/valor, por ejemplo: Db.Sp("sp_Socio_Consultar", "@buscar", texto).
/// </summary>
public static class Db
{
    public static string Cadena { get; set; } =
        @"Server=.\SQLEXPRESS;Database=GimnasioDB;Integrated Security=True;TrustServerCertificate=True";

    static SqlCommand Comando(SqlConnection cn, string texto, CommandType tipo, object?[] p)
    {
        var cmd = new SqlCommand(texto, cn) { CommandType = tipo };
        for (int i = 0; i + 1 < p.Length; i += 2)
            cmd.Parameters.AddWithValue((string)p[i]!, p[i + 1] ?? DBNull.Value);
        return cmd;
    }

    /// <summary>Ejecuta un procedimiento almacenado y devuelve su primer resultado.</summary>
    public static DataTable Sp(string procedimiento, params object?[] parametros)
    {
        var ds = SpVarios(procedimiento, parametros);
        return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
    }

    /// <summary>Ejecuta un procedimiento que devuelve varios resultados (por ejemplo sp_Reporte_Ingresos).</summary>
    public static DataSet SpVarios(string procedimiento, params object?[] parametros)
    {
        using var cn = new SqlConnection(Cadena);
        using var da = new SqlDataAdapter(Comando(cn, procedimiento, CommandType.StoredProcedure, parametros));
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }

    /// <summary>Ejecuta un procedimiento que no devuelve datos.</summary>
    public static void SpEjecutar(string procedimiento, params object?[] parametros)
    {
        using var cn = new SqlConnection(Cadena);
        cn.Open();
        Comando(cn, procedimiento, CommandType.StoredProcedure, parametros).ExecuteNonQuery();
    }

    /// <summary>Consulta de texto (se usa para leer las vistas: vw_Socios, vw_Ingresos_Mensuales...).</summary>
    public static DataTable Consulta(string sql, params object?[] parametros)
    {
        using var cn = new SqlConnection(Cadena);
        using var da = new SqlDataAdapter(Comando(cn, sql, CommandType.Text, parametros));
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static object? Escalar(string sql, params object?[] parametros)
    {
        using var cn = new SqlConnection(Cadena);
        cn.Open();
        var r = Comando(cn, sql, CommandType.Text, parametros).ExecuteScalar();
        return r == DBNull.Value ? null : r;
    }

    /// <summary>Comprueba que se pueda abrir la conexión.</summary>
    public static bool Probar(out string error)
    {
        try
        {
            using var cn = new SqlConnection(Cadena);
            cn.Open();
            error = "";
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }
}
