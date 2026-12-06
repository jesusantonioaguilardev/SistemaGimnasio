using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace GimnasioApp.Comun;

/// <summary>Colores, fuentes y utilidades de interfaz que comparten todas las pantallas.</summary>
public static class Ui
{
    // Paleta del sistema
    public static readonly Color Fondo = Color.FromArgb(244, 245, 247);
    public static readonly Color Panel = Color.White;
    public static readonly Color Lateral = Color.FromArgb(31, 36, 48);
    public static readonly Color LateralHover = Color.FromArgb(44, 51, 66);
    public static readonly Color Acento = Color.FromArgb(242, 98, 46);
    public static readonly Color AcentoOscuro = Color.FromArgb(214, 78, 30);
    public static readonly Color Texto = Color.FromArgb(33, 37, 41);
    public static readonly Color TextoSuave = Color.FromArgb(108, 117, 125);
    public static readonly Color Borde = Color.FromArgb(222, 226, 230);
    public static readonly Color Verde = Color.FromArgb(25, 135, 84);
    public static readonly Color Rojo = Color.FromArgb(200, 35, 51);
    public static readonly Color Gris = Color.FromArgb(134, 142, 150);
    public static readonly Color Ambar = Color.FromArgb(214, 140, 0);

    public static readonly Font Normal = new("Segoe UI", 10F);
    public static readonly Font Negrita = new("Segoe UI Semibold", 10F);
    public static readonly Font Titulo = new("Segoe UI Semibold", 16F);
    public static readonly Font Subtitulo = new("Segoe UI", 9F);
    public static readonly Font Grande = new("Segoe UI Semibold", 22F);

    public static Button Boton(string texto, bool principal = false, int ancho = 120)
    {
        var b = new Button
        {
            Text = texto,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(ancho, 34),
            Padding = new Padding(10, 0, 10, 0),
            FlatStyle = FlatStyle.Flat,
            Font = Negrita,
            Cursor = Cursors.Hand,
            BackColor = principal ? Acento : Color.White,
            ForeColor = principal ? Color.White : Texto,
            Margin = new Padding(0, 0, 8, 0),
        };
        b.FlatAppearance.BorderColor = principal ? Acento : Borde;
        b.FlatAppearance.MouseOverBackColor = principal ? AcentoOscuro : Color.FromArgb(248, 249, 250);
        return b;
    }

    public static void EstiloGrid(DataGridView g)
    {
        g.Dock = DockStyle.Fill;
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.RowHeadersVisible = false;
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.None;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Borde;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeight = 36;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
        g.ColumnHeadersDefaultCellStyle.ForeColor = TextoSuave;
        g.ColumnHeadersDefaultCellStyle.Font = Negrita;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 249, 250);
        g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        g.Resize += (s, e) => AjustarColumnas(g);
        g.DefaultCellStyle.Font = Normal;
        g.DefaultCellStyle.ForeColor = Texto;
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 236, 228);
        g.DefaultCellStyle.SelectionForeColor = Texto;
        g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        g.RowTemplate.Height = 32;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 252, 253);
    }

    /// <summary>Pone encabezados legibles, oculta columnas y da formato a fechas y dinero.</summary>
    public static void Columnas(DataGridView g, Dictionary<string, string> titulos, params string[] ocultas)
    {
        foreach (DataGridViewColumn c in g.Columns)
        {
            if (ocultas.Contains(c.DataPropertyName)) { c.Visible = false; continue; }
            if (titulos.TryGetValue(c.DataPropertyName, out var t)) c.HeaderText = t;
            if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (c.ValueType == typeof(decimal))
            {
                c.DefaultCellStyle.Format = "C2";
                c.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("es-MX");
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
        // El orden de las columnas sigue el orden del diccionario de títulos
        int orden = 0;
        foreach (var nombre in titulos.Keys)
        {
            var col = g.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.DataPropertyName == nombre);
            if (col is not null && col.Visible) col.DisplayIndex = orden++;
        }
        AjustarColumnas(g);
    }

    /// <summary>Ajusta cada columna a su contenido; si sobra espacio lo reparte, y si no cabe
    /// aparece la barra de desplazamiento horizontal en lugar de recortar el texto.</summary>
    public static void AjustarColumnas(DataGridView g)
    {
        if (g.Columns.Count == 0 || g.ClientSize.Width <= 0) return;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        g.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        var visibles = g.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
        foreach (var c in visibles) c.Width = Math.Min(c.Width + 6, 320);
        int total = visibles.Sum(c => c.Width);
        if (total < g.ClientSize.Width)
        {
            foreach (var c in visibles) { c.MinimumWidth = c.Width; c.FillWeight = c.Width; }
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }

    /// <summary>Colorea una columna de estado (Vigente, Activo, Vencida, Inactivo...).</summary>
    public static void ColorEstado(DataGridView g, string columna)
    {
        g.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || g.Columns[e.ColumnIndex].DataPropertyName != columna || e.Value is null) return;
            var v = e.Value.ToString();
            e.CellStyle!.ForeColor = v switch
            {
                "Vigente" or "Activo" or "Activa" => Verde,
                "Vencida" => Rojo,
                "Cancelada" or "Inactivo" or "Finalizada" => Gris,
                _ => Texto,
            };
            e.CellStyle.Font = Negrita;
        };
    }

    public static string Dinero(decimal v) => v.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("es-MX"));

    /// <summary>Muestra un error. Los errores lanzados con THROW en los procedimientos (50000+) se
    /// muestran tal cual porque ya están redactados para el usuario.</summary>
    public static void Error(Exception ex)
    {
        string msg = ex is SqlException sql
            ? (sql.Number >= 50000 ? sql.Errors[0].Message : TraducirSql(sql))
            : ex.Message;
        MessageBox.Show(msg, "No se pudo completar la operación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    static string TraducirSql(SqlException ex) => ex.Number switch
    {
        2627 or 2601 => "Ya existe un registro con esos datos (valor repetido).",
        547 => "La operación no cumple una regla de la base de datos (llave foránea o CHECK).\n\n" + ex.Message,
        -1 or 2 or 53 or 4060 => "No se pudo conectar con SQL Server. Verifica que el servicio SQL Server (SQLEXPRESS) esté iniciado y que exista la base de datos GimnasioDB.",
        _ => "Error de base de datos: " + ex.Message,
    };

    public static void Aviso(string msg) =>
        MessageBox.Show(msg, "Sistema de Gimnasio", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirmar(string msg) =>
        MessageBox.Show(msg, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static bool CorreoValido(string c) => Regex.IsMatch(c, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    public static bool TelefonoValido(string t) => Regex.IsMatch(t, @"^\d{10,12}$");

    /// <summary>Valor de una columna de la fila seleccionada del grid (null si no hay selección).</summary>
    public static object? Seleccion(DataGridView g, string columna)
    {
        if (g.CurrentRow is null || g.CurrentRow.Index < 0) return null;
        var v = g.CurrentRow.Cells[columna].Value;
        return v == DBNull.Value ? null : v;
    }
}
