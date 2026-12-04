using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MadelinFashion
{
    public class PanelRedondeado : Panel
    {
        public int Radio { get; set; } = 18;
        public Color ColorFondo { get; set; } = Color.White;
        public Color ColorBorde { get; set; } = Color.Empty;
        public bool Sombra { get; set; } = true;

        public PanelRedondeado()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int s = Sombra ? 5 : 0;
            Rectangle r = new Rectangle(0, 0, Width - 1 - s, Height - 1 - s);

            for (int i = 1; i <= s; i++)
            {
                Rectangle rs = new Rectangle(i, i, r.Width, r.Height);
                using (GraphicsPath ps = Tema.Redondo(rs, Radio))
                using (SolidBrush bs = new SolidBrush(Color.FromArgb(9, 120, 30, 70)))
                    g.FillPath(bs, ps);
            }

            using (GraphicsPath p = Tema.Redondo(r, Radio))
            {
                using (SolidBrush b = new SolidBrush(ColorFondo))
                    g.FillPath(b, p);
                if (ColorBorde.A > 0)
                    using (Pen pen = new Pen(ColorBorde, 1.5f))
                        g.DrawPath(pen, p);
            }
            base.OnPaint(e);
        }
    }

    public class PanelDegradado : Panel
    {
        public Color ColorInicio { get; set; } = Tema.RosaSuave;
        public Color ColorFin { get; set; } = Color.White;
        public float Angulo { get; set; } = 45f;

        public PanelDegradado()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            using (LinearGradientBrush b = new LinearGradientBrush(ClientRectangle, ColorInicio, ColorFin, Angulo))
                e.Graphics.FillRectangle(b, ClientRectangle);
        }
    }

    public class BotonRosa : Control, IButtonControl
    {
        bool hover;

        public int Radio { get; set; } = 10;
        public Color ColorNormal { get; set; } = Tema.Rosa;
        public Color ColorHover { get; set; } = Tema.RosaOscuro;
        public Color ColorTexto { get; set; } = Color.White;
        public Color ColorBorde { get; set; } = Color.Empty;
        public bool TextoIzquierda { get; set; }
        public DialogResult DialogResult { get; set; }

        public BotonRosa()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = Tema.Fuente(10, FontStyle.Bold);
            Size = new Size(150, 40);
        }

        public void NotifyDefault(bool value) { }

        public void PerformClick()
        {
            OnClick(EventArgs.Empty);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fondo = hover ? ColorHover : ColorNormal;

            using (GraphicsPath p = Tema.Redondo(r, Radio))
            {
                if (fondo.A > 0)
                    using (SolidBrush b = new SolidBrush(fondo))
                        g.FillPath(b, p);
                if (ColorBorde.A > 0)
                    using (Pen pen = new Pen(ColorBorde, 1.5f))
                        g.DrawPath(pen, p);
            }

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;
            Rectangle rt = r;
            if (TextoIzquierda)
            {
                flags |= TextFormatFlags.Left;
                rt = new Rectangle(16, 0, Width - 20, Height);
            }
            else
            {
                flags |= TextFormatFlags.HorizontalCenter;
            }
            TextRenderer.DrawText(g, Text, Font, rt, ColorTexto, flags);
        }
    }
}