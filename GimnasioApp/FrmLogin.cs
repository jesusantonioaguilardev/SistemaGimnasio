using GimnasioApp.Comun;
using GimnasioApp.Datos;

namespace GimnasioApp;

/// <summary>
/// Inicio de sesión.  Elaboró: Aguilar Corrales Jesús Antonio
/// Usa: sp_Usuario_Login (la contraseña se compara como hash SHA2_256 en la base de datos).
/// </summary>
public class FrmLogin : Form
{
    readonly TextBox txtUsuario = new() { Font = new Font("Segoe UI", 12F), Width = 300 };
    readonly TextBox txtContrasena = new() { Font = new Font("Segoe UI", 12F), Width = 300, UseSystemPasswordChar = true };
    readonly Label lblError = new() { ForeColor = Ui.Rojo, AutoSize = true, MaximumSize = new Size(300, 0) };

    public FrmLogin()
    {
        Text = "Sistema de Gestión de Gimnasio";
        Font = Ui.Normal;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(760, 440);
        BackColor = Color.White;

        // Panel izquierdo con la marca
        var marca = new Panel { Dock = DockStyle.Left, Width = 340, BackColor = Ui.Lateral };
        marca.Paint += (s, e) =>
        {
            using var b = new SolidBrush(Ui.Acento);
            e.Graphics.FillRectangle(b, 40, 150, 56, 6);
        };
        marca.Controls.Add(new Label { Text = "GYM", Font = new Font("Segoe UI Black", 36F), ForeColor = Color.White, AutoSize = true, Location = new Point(34, 80) });
        marca.Controls.Add(new Label { Text = "Sistema de Gestión\nde Gimnasio", Font = new Font("Segoe UI Semibold", 15F), ForeColor = Color.White, AutoSize = true, Location = new Point(38, 172) });
        marca.Controls.Add(new Label { Text = "Socios · Membresías · Entrenadores · Pagos", Font = Ui.Subtitulo, ForeColor = Color.FromArgb(173, 181, 189), AutoSize = true, Location = new Point(40, 250) });
        marca.Controls.Add(new Label { Text = "Taller de Base de Datos · ITH", Font = Ui.Subtitulo, ForeColor = Color.FromArgb(134, 142, 150), AutoSize = true, Location = new Point(40, 395) });

        var btnEntrar = Ui.Boton("Iniciar sesión", true, 300);
        btnEntrar.MinimumSize = new Size(300, 40);
        btnEntrar.Click += (s, e) => Entrar();
        AcceptButton = btnEntrar;

        var form = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, Location = new Point(380, 70), Size = new Size(340, 340), WrapContents = false };
        form.Controls.Add(new Label { Text = "Bienvenido", Font = Ui.Titulo, ForeColor = Ui.Texto, AutoSize = true });
        form.Controls.Add(new Label { Text = "Ingresa tus datos para continuar", ForeColor = Ui.TextoSuave, AutoSize = true, Margin = new Padding(3, 0, 3, 22) });
        form.Controls.Add(new Label { Text = "Usuario", ForeColor = Ui.TextoSuave, AutoSize = true });
        form.Controls.Add(txtUsuario);
        form.Controls.Add(new Label { Text = "Contraseña", ForeColor = Ui.TextoSuave, AutoSize = true, Margin = new Padding(3, 12, 3, 3) });
        form.Controls.Add(txtContrasena);
        lblError.Margin = new Padding(3, 8, 3, 8);
        form.Controls.Add(lblError);
        form.Controls.Add(btnEntrar);

        Controls.Add(form);
        Controls.Add(marca);
    }

    void Entrar()
    {
        lblError.Text = "";
        if (txtUsuario.Text.Trim() == "" || txtContrasena.Text == "")
        {
            lblError.Text = "Escribe tu usuario y tu contraseña.";
            return;
        }
        try
        {
            Cursor = Cursors.WaitCursor;
            var dt = Db.Sp("sp_Usuario_Login", "@usuario", txtUsuario.Text.Trim(), "@contrasena", txtContrasena.Text);
            if (dt.Rows.Count == 0)
            {
                lblError.Text = "Usuario o contraseña incorrectos.";
                txtContrasena.SelectAll();
                txtContrasena.Focus();
                return;
            }
            var r = dt.Rows[0];
            Sesion.IdUsuario = (int)r["id_usuario"];
            Sesion.Usuario = r["usuario"].ToString()!;
            Sesion.Nombre = r["nombre"].ToString()!;
            Sesion.Rol = r["rol"].ToString()!;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Ui.Error(ex); }
        finally { Cursor = Cursors.Default; }
    }
}
