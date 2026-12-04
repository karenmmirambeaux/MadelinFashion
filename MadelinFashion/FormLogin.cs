using System;
using System.Drawing;
using System.Windows.Forms;

namespace MadelinFashion
{
    public class FormLogin : Form
    {
        TextBox txtUsuario;
        TextBox txtClave;
        Label lblError;

        public FormLogin()
        {
            Text = "Madelin Fashion - Iniciar sesión";
            ClientSize = new Size(820, 500);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;
            Font = Tema.Fuente(10);
            DoubleBuffered = true;

            PanelDegradado lateral = new PanelDegradado
            {
                Dock = DockStyle.Left,
                Width = 380,
                ColorInicio = Tema.Rosa,
                ColorFin = Color.FromArgb(245, 150, 190),
                Angulo = 60f
            };
            Controls.Add(lateral);

            Tema.Etiqueta(lateral, "👗", Tema.Emoji(60), Color.White, 0, 60, 380, 130, ContentAlignment.MiddleCenter);
            Tema.Etiqueta(lateral, "Madelin", Tema.Script(40), Color.White, 0, 190, 380, 80, ContentAlignment.MiddleCenter);
            Tema.Etiqueta(lateral, "Fashion", Tema.Script(26), Color.White, 0, 262, 380, 60, ContentAlignment.MiddleCenter);
            Tema.Etiqueta(lateral, "Moda que te hace brillar ♥", Tema.Fuente(12, FontStyle.Italic), Color.White, 0, 330, 380, 30, ContentAlignment.MiddleCenter);
            Tema.Etiqueta(lateral, "© 2026 Madelin Fashion", Tema.Fuente(8.5f), Color.FromArgb(255, 230, 240), 0, 460, 380, 25, ContentAlignment.MiddleCenter);

            int x = 440;
            Tema.Etiqueta(this, "Bienvenido(a)", Tema.Fuente(22, FontStyle.Bold), Tema.Oscuro, x, 50, 330, 48);
            Tema.Etiqueta(this, "Inicia sesión para continuar", Tema.Fuente(10.5f), Tema.Gris, x, 98, 330, 25);

            Tema.Etiqueta(this, "Usuario", Tema.Fuente(9.5f, FontStyle.Bold), Tema.Oscuro, x, 148, 330, 22);
            txtUsuario = CrearCampo(x, 172, false);

            Tema.Etiqueta(this, "Contraseña", Tema.Fuente(9.5f, FontStyle.Bold), Tema.Oscuro, x, 232, 330, 22);
            txtClave = CrearCampo(x, 256, true);

            CheckBox chkMostrar = new CheckBox
            {
                Text = "Mostrar contraseña",
                Font = Tema.Fuente(9),
                ForeColor = Tema.Gris,
                Location = new Point(x, 312),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            chkMostrar.CheckedChanged += (s, e) => txtClave.UseSystemPasswordChar = !chkMostrar.Checked;
            Controls.Add(chkMostrar);

            lblError = Tema.Etiqueta(this, "", Tema.Fuente(9, FontStyle.Bold), Color.FromArgb(200, 40, 60), x, 340, 330, 24);

            BotonRosa btnEntrar = new BotonRosa
            {
                Text = "Iniciar sesión",
                Location = new Point(x, 372),
                Size = new Size(330, 46),
                Font = Tema.Fuente(11, FontStyle.Bold)
            };
            btnEntrar.Click += BtnEntrar_Click;
            Controls.Add(btnEntrar);
            AcceptButton = btnEntrar;

            Tema.Etiqueta(this, "Usuario: admin   •   Contraseña: 1234", Tema.Fuente(8.5f), Tema.Gris, x, 438, 330, 22, ContentAlignment.MiddleCenter);
        }

        TextBox CrearCampo(int x, int y, bool clave)
        {
            PanelRedondeado marco = new PanelRedondeado
            {
                Location = new Point(x, y),
                Size = new Size(330, 44),
                Radio = 10,
                Sombra = false,
                ColorFondo = Tema.Fondo,
                ColorBorde = Tema.RosaBorde
            };

            TextBox t = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = Tema.Fuente(11.5f),
                BackColor = Tema.Fondo,
                ForeColor = Tema.Oscuro,
                Location = new Point(14, 12),
                Width = 300,
                UseSystemPasswordChar = clave
            };
            t.Enter += (s, e) => { marco.ColorBorde = Tema.Rosa; marco.Invalidate(); };
            t.Leave += (s, e) => { marco.ColorBorde = Tema.RosaBorde; marco.Invalidate(); };
            t.TextChanged += (s, e) => lblError.Text = "";

            marco.Controls.Add(t);
            Controls.Add(marco);
            return t;
        }

        void BtnEntrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();

            if (usuario == "" || txtClave.Text == "")
            {
                lblError.Text = "Completa todos los campos.";
                return;
            }

            if (usuario != "admin" || txtClave.Text != "1234")
            {
                txtClave.Clear();
                txtClave.Focus();
                lblError.Text = "Usuario o contraseña incorrectos.";
                return;
            }

            FormPrincipal principal = new FormPrincipal(usuario);
            principal.FormClosed += (s, ev) =>
            {
                if (principal.CerroSesion)
                {
                    txtClave.Clear();
                    lblError.Text = "";
                    Show();
                    txtClave.Focus();
                }
                else
                {
                    Close();
                }
            };
            Hide();
            principal.Show();
        }
    }
}