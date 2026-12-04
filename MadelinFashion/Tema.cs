using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace MadelinFashion
{
    public static class Tema
    {
        public static readonly Color Rosa = Color.FromArgb(219, 68, 136);
        public static readonly Color RosaOscuro = Color.FromArgb(190, 45, 112);
        public static readonly Color RosaSuave = Color.FromArgb(253, 236, 244);
        public static readonly Color RosaClaro = Color.FromArgb(250, 221, 234);
        public static readonly Color RosaBorde = Color.FromArgb(244, 196, 218);
        public static readonly Color Fondo = Color.FromArgb(252, 246, 249);
        public static readonly Color Oscuro = Color.FromArgb(52, 24, 40);
        public static readonly Color Gris = Color.FromArgb(130, 115, 125);

        public static Font Fuente(float tam, FontStyle estilo = FontStyle.Regular)
        {
            return new Font("Segoe UI", tam, estilo);
        }

        public static Font Script(float tam)
        {
            return new Font("Segoe Script", tam, FontStyle.Bold);
        }

        public static Font Emoji(float tam)
        {
            return new Font("Segoe UI Emoji", tam);
        }

        public static GraphicsPath Redondo(Rectangle r, int radio)
        {
            GraphicsPath p = new GraphicsPath();
            int d = Math.Min(radio * 2, Math.Min(r.Width, r.Height));
            if (d <= 0)
            {
                p.AddRectangle(r);
                return p;
            }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static Label Etiqueta(Control padre, string texto, Font fuente, Color color, int x, int y, int ancho, int alto, ContentAlignment alineacion = ContentAlignment.MiddleLeft)
        {
            Label l = new Label
            {
                Text = texto,
                Font = fuente,
                ForeColor = color,
                BackColor = Color.Transparent,
                AutoSize = false,
                TextAlign = alineacion,
                Location = new Point(x, y),
                Size = new Size(ancho, alto)
            };
            padre.Controls.Add(l);
            return l;
        }

        public static Image CargarImagen(string nombre)
        {
            if (string.IsNullOrEmpty(nombre)) return null;
            foreach (string ext in new[] { ".png", ".jpg", ".jpeg" })
            {
                string ruta = Path.Combine(Application.StartupPath, "Imagenes", nombre + ext);
                if (File.Exists(ruta)) return Image.FromFile(ruta);
            }
            return null;
        }
    }
}