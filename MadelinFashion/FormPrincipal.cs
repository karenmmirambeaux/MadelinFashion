using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MadelinFashion
{
    public class FormPrincipal : Form
    {
        public bool CerroSesion { get; private set; }

        const string TextoBuscar = "Buscar productos...";

        readonly List<Producto> productos = new List<Producto>();
        readonly List<Producto> carrito = new List<Producto>();
        readonly List<BotonRosa> botonesCategoria = new List<BotonRosa>();

        readonly BotonRosa btnInicio = new BotonRosa();
        readonly BotonRosa btnRopa = new BotonRosa();
        readonly FlowLayoutPanel panelProductos = new FlowLayoutPanel();
        readonly ListBox listaCarrito = new ListBox();
        readonly TextBox txtBuscar = new TextBox();
        readonly Font fuenteItem = Tema.Fuente(9.5f, FontStyle.Bold);
        readonly Font fuentePrecioItem = Tema.Fuente(9.5f);

        Panel panelInicio = new Panel();
        Panel panelRopa = new Panel();
        Label lblTitulo = new Label();
        Label lblResultados = new Label();
        Label lblCantidad = new Label();
        Label lblTotal = new Label();
        string categoriaActual = "Todas";

        public FormPrincipal(string usuario)
        {
            Text = "Madelin Fashion";
            ClientSize = new Size(1200, 680);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Tema.Fondo;
            Font = Tema.Fuente(10);
            DoubleBuffered = true;

            CargarProductos();

            Panel contenido = new Panel { Dock = DockStyle.Fill };
            Controls.Add(contenido);
            Controls.Add(CrearBarraSuperior(usuario));

            panelInicio = CrearInicio();
            panelRopa = CrearRopa();
            contenido.Controls.Add(panelInicio);
            contenido.Controls.Add(panelRopa);

            MostrarSeccion(true);
            FiltrarCategoria("Todas");
            ActualizarCarrito();
        }

        void CargarProductos()
        {
            productos.Add(new Producto("Top Manga Puff", 800, "Mujer", "👚", "top-manga-puff"));
            productos.Add(new Producto("Jeans Wide Leg", 1500, "Mujer", "👖", "jeans-wide-leg"));
            productos.Add(new Producto("Vestido Elegante", 1800, "Mujer", "👗", "vestido-elegante"));
            productos.Add(new Producto("Tenis Blancos", 2000, "Mujer", "👟", "tenis-blancos"));
            productos.Add(new Producto("Camiseta Básica", 600, "Hombre", "👕", "camiseta-basica"));
            productos.Add(new Producto("Pantalón Jeans", 1400, "Hombre", "👖", "pantalon-jeans"));
            productos.Add(new Producto("Zapatos Casuales", 2200, "Hombre", "👞", "zapatos-casuales"));
            productos.Add(new Producto("Gorra Deportiva", 500, "Hombre", "🧢", "gorra-deportiva"));
            productos.Add(new Producto("Cartera Rosa", 1200, "Accesorios", "👜", "cartera-rosa"));
            productos.Add(new Producto("Gafas de Sol", 700, "Accesorios", "🕶", "gafas-de-sol"));
            productos.Add(new Producto("Reloj Clásico", 1600, "Accesorios", "⌚", "reloj-clasico"));
            productos.Add(new Producto("Anillo Brillante", 900, "Accesorios", "💍", "anillo-brillante"));
        }

        Panel CrearBarraSuperior(string usuario)
        {
            Panel barra = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.White };
            barra.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Tema.RosaBorde))
                    e.Graphics.DrawLine(p, 0, barra.Height - 1, barra.Width, barra.Height - 1);
            };

            Tema.Etiqueta(barra, "👗", Tema.Emoji(20), Tema.Rosa, 20, 12, 45, 46, ContentAlignment.MiddleCenter);
            Tema.Etiqueta(barra, "Madelin Fashion", Tema.Script(17), Tema.Oscuro, 65, 10, 290, 50);

            btnInicio.Text = "Inicio";
            btnInicio.Location = new Point(380, 15);
            btnInicio.Size = new Size(110, 40);
            btnInicio.Radio = 20;
            btnInicio.Click += (s, e) => MostrarSeccion(true);

            btnRopa.Text = "Ropa";
            btnRopa.Location = new Point(500, 15);
            btnRopa.Size = new Size(110, 40);
            btnRopa.Radio = 20;
            btnRopa.Click += (s, e) => MostrarSeccion(false);

            Tema.Etiqueta(barra, "Hola, " + usuario, Tema.Fuente(10, FontStyle.Bold), Tema.Oscuro, 850, 15, 180, 40, ContentAlignment.MiddleRight);

            BotonRosa btnSalir = new BotonRosa
            {
                Text = "Cerrar sesión",
                Location = new Point(1045, 15),
                Size = new Size(135, 40),
                Radio = 20,
                ColorNormal = Color.White,
                ColorHover = Tema.RosaSuave,
                ColorTexto = Tema.Rosa,
                ColorBorde = Tema.Rosa
            };
            btnSalir.Click += (s, e) =>
            {
                if (MessageBox.Show("¿Deseas cerrar sesión?", "Madelin Fashion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    CerroSesion = true;
                    Close();
                }
            };

            barra.Controls.Add(btnInicio);
            barra.Controls.Add(btnRopa);
            barra.Controls.Add(btnSalir);
            return barra;
        }

        void MostrarSeccion(bool inicio)
        {
            panelInicio.Visible = inicio;
            panelRopa.Visible = !inicio;
            EstiloNav(btnInicio, inicio);
            EstiloNav(btnRopa, !inicio);
        }

        void EstiloNav(BotonRosa b, bool activo)
        {
            b.ColorNormal = activo ? Tema.RosaClaro : Color.Transparent;
            b.ColorHover = Tema.RosaClaro;
            b.ColorTexto = activo ? Tema.RosaOscuro : Tema.Oscuro;
            b.Invalidate();
        }

        Panel CrearInicio()
        {
            PanelDegradado p = new PanelDegradado
            {
                Dock = DockStyle.Fill,
                ColorInicio = Tema.RosaSuave,
                ColorFin = Color.White,
                Angulo = 0f
            };

            PanelRedondeado marcoImagen = new PanelRedondeado
            {
                Location = new Point(40, 30),
                Size = new Size(330, 425),
                Radio = 24,
                ColorFondo = Tema.RosaClaro
            };
            Image portada = Tema.CargarImagen("portada");
            if (portada != null)
            {
                marcoImagen.Controls.Add(new PictureBox
                {
                    Image = portada,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Transparent,
                    Location = new Point(15, 15),
                    Size = new Size(295, 390)
                });
            }
            else
            {
                Tema.Etiqueta(marcoImagen, "👗", Tema.Emoji(120), Tema.Rosa, 0, 0, 325, 420, ContentAlignment.MiddleCenter);
            }
            p.Controls.Add(marcoImagen);

            Tema.Etiqueta(p, "NUEVA COLECCIÓN 2026", Tema.Fuente(10, FontStyle.Bold), Tema.Rosa, 410, 50, 400, 25);
            Tema.Etiqueta(p, "Madelin", Tema.Script(52), Tema.Oscuro, 400, 75, 430, 115);
            Tema.Etiqueta(p, "Fashion", Tema.Script(36), Tema.Rosa, 460, 175, 370, 85);
            Tema.Etiqueta(p, "Descubre prendas y accesorios pensados para que\nte veas y te sientas increíble todos los días.",
                Tema.Fuente(11.5f), Tema.Gris, 410, 270, 420, 55, ContentAlignment.TopLeft);

            BotonRosa btnColeccion = new BotonRosa
            {
                Text = "Ver colección",
                Location = new Point(410, 345),
                Size = new Size(180, 48),
                Radio = 24,
                Font = Tema.Fuente(11, FontStyle.Bold)
            };
            btnColeccion.Click += (s, e) => { FiltrarCategoria("Todas"); MostrarSeccion(false); };

            BotonRosa btnAccesorios = new BotonRosa
            {
                Text = "Accesorios",
                Location = new Point(605, 345),
                Size = new Size(160, 48),
                Radio = 24,
                Font = Tema.Fuente(11, FontStyle.Bold),
                ColorNormal = Color.White,
                ColorHover = Tema.RosaSuave,
                ColorTexto = Tema.Rosa,
                ColorBorde = Tema.Rosa
            };
            btnAccesorios.Click += (s, e) => { FiltrarCategoria("Accesorios"); MostrarSeccion(false); };

            p.Controls.Add(btnColeccion);
            p.Controls.Add(btnAccesorios);

            int categorias = productos.Select(x => x.Categoria).Distinct().Count();
            p.Controls.Add(CrearTarjetaDato("🛍", productos.Count.ToString(), "Productos", 860, 30, 150));
            p.Controls.Add(CrearTarjetaDato("🏷", categorias.ToString(), "Categorías", 1020, 30, 150));
            p.Controls.Add(CrearTarjetaDato("⭐", "100%", "Clientes felices", 860, 195, 310));

            string[] iconos = { "💎", "💸", "💬" };
            string[] textos = { "Calidad garantizada", "Precios accesibles", "Atención personalizada" };
            for (int i = 0; i < iconos.Length; i++)
            {
                PanelRedondeado b = new PanelRedondeado
                {
                    Location = new Point(40 + i * 380, 482),
                    Size = new Size(365, 75),
                    Radio = 16,
                    ColorFondo = Color.White
                };
                Tema.Etiqueta(b, iconos[i], Tema.Emoji(18), Tema.Rosa, 20, 10, 50, 50, ContentAlignment.MiddleCenter);
                Tema.Etiqueta(b, textos[i], Tema.Fuente(11.5f, FontStyle.Bold), Tema.Oscuro, 80, 10, 270, 50);
                p.Controls.Add(b);
            }

            return p;
        }

        PanelRedondeado CrearTarjetaDato(string icono, string valor, string titulo, int x, int y, int ancho)
        {
            PanelRedondeado t = new PanelRedondeado
            {
                Location = new Point(x, y),
                Size = new Size(ancho, 150),
                Radio = 20,
                ColorFondo = Color.White
            };
            int a = ancho - 5;
            Tema.Etiqueta(t, icono, Tema.Emoji(20), Tema.Rosa, 0, 10, a, 42, ContentAlignment.MiddleCenter);
            Tema.Etiqueta(t, valor, Tema.Fuente(24, FontStyle.Bold), Tema.Oscuro, 0, 52, a, 50, ContentAlignment.MiddleCenter);
            Tema.Etiqueta(t, titulo, Tema.Fuente(10), Tema.Gris, 0, 102, a, 28, ContentAlignment.MiddleCenter);
            return t;
        }

        Panel CrearRopa()
        {
            Panel p = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fondo };

            Panel izq = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.White };
            izq.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Tema.RosaBorde))
                    e.Graphics.DrawLine(pen, izq.Width - 1, 0, izq.Width - 1, izq.Height);
            };
            Tema.Etiqueta(izq, "Categorías", Tema.Fuente(14, FontStyle.Bold), Tema.Oscuro, 20, 20, 180, 35);

            string[] categorias = { "Todas", "Mujer", "Hombre", "Accesorios" };
            int fila = 0;
            foreach (string cat in categorias)
            {
                int cantidad = cat == "Todas" ? productos.Count : productos.Count(x => x.Categoria == cat);
                BotonRosa b = new BotonRosa
                {
                    Text = cat + "  (" + cantidad + ")",
                    Tag = cat,
                    Location = new Point(15, 70 + fila * 52),
                    Size = new Size(190, 44),
                    Radio = 12,
                    TextoIzquierda = true
                };
                b.Click += (s, e) => FiltrarCategoria(cat);
                botonesCategoria.Add(b);
                izq.Controls.Add(b);
                fila++;
            }

            Tema.Etiqueta(izq, "Compra\ncon estilo ♥", Tema.Script(16), Tema.Rosa, 0, 330, 220, 90, ContentAlignment.MiddleCenter);
            Tema.Etiqueta(izq, "🛍", Tema.Emoji(48), Tema.Rosa, 0, 425, 220, 110, ContentAlignment.MiddleCenter);

            Panel der = new Panel { Dock = DockStyle.Right, Width = 270, BackColor = Color.White };
            der.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Tema.RosaBorde))
                    e.Graphics.DrawLine(pen, 0, 0, 0, der.Height);
            };
            Tema.Etiqueta(der, "Tu carrito", Tema.Fuente(14, FontStyle.Bold), Tema.Oscuro, 20, 20, 230, 35);
            lblCantidad = Tema.Etiqueta(der, "0 artículos", Tema.Fuente(9.5f), Tema.Gris, 20, 52, 230, 22);

            PanelRedondeado marcoLista = new PanelRedondeado
            {
                Location = new Point(15, 82),
                Size = new Size(240, 295),
                Radio = 12,
                Sombra = false,
                ColorFondo = Tema.Fondo,
                ColorBorde = Tema.RosaBorde
            };
            listaCarrito.BorderStyle = BorderStyle.None;
            listaCarrito.BackColor = Tema.Fondo;
            listaCarrito.ForeColor = Tema.Oscuro;
            listaCarrito.IntegralHeight = false;
            listaCarrito.DrawMode = DrawMode.OwnerDrawFixed;
            listaCarrito.ItemHeight = 34;
            listaCarrito.Location = new Point(8, 8);
            listaCarrito.Size = new Size(222, 277);
            listaCarrito.DrawItem += ListaCarrito_DrawItem;
            listaCarrito.DoubleClick += (s, e) =>
            {
                int i = listaCarrito.SelectedIndex;
                if (i >= 0)
                {
                    carrito.RemoveAt(i);
                    ActualizarCarrito();
                }
            };
            marcoLista.Controls.Add(listaCarrito);
            der.Controls.Add(marcoLista);

            Tema.Etiqueta(der, "Doble clic en un artículo para quitarlo", Tema.Fuente(8), Tema.Gris, 15, 380, 240, 20, ContentAlignment.MiddleCenter);
            Tema.Etiqueta(der, "Total", Tema.Fuente(11), Tema.Gris, 20, 410, 100, 36);
            lblTotal = Tema.Etiqueta(der, "RD$ 0", Tema.Fuente(16, FontStyle.Bold), Tema.Rosa, 100, 408, 150, 40, ContentAlignment.MiddleRight);

            BotonRosa btnFinalizar = new BotonRosa
            {
                Text = "Finalizar compra",
                Location = new Point(15, 458),
                Size = new Size(240, 46),
                Font = Tema.Fuente(11, FontStyle.Bold)
            };
            btnFinalizar.Click += BtnFinalizar_Click;

            BotonRosa btnVaciar = new BotonRosa
            {
                Text = "Vaciar carrito",
                Location = new Point(15, 512),
                Size = new Size(240, 40),
                ColorNormal = Color.White,
                ColorHover = Tema.RosaSuave,
                ColorTexto = Tema.Rosa,
                ColorBorde = Tema.Rosa
            };
            btnVaciar.Click += BtnVaciar_Click;

            der.Controls.Add(btnFinalizar);
            der.Controls.Add(btnVaciar);

            Panel centro = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fondo };
            Panel barra = new Panel { Dock = DockStyle.Top, Height = 75, BackColor = Tema.Fondo };
            lblTitulo = Tema.Etiqueta(barra, "Todos los productos", Tema.Fuente(16, FontStyle.Bold), Tema.Oscuro, 25, 10, 380, 34);
            lblResultados = Tema.Etiqueta(barra, "", Tema.Fuente(9.5f), Tema.Gris, 25, 42, 380, 22);

            PanelRedondeado marcoBuscar = new PanelRedondeado
            {
                Location = new Point(440, 18),
                Size = new Size(250, 40),
                Radio = 20,
                Sombra = false,
                ColorFondo = Color.White,
                ColorBorde = Tema.RosaBorde
            };
            txtBuscar.BorderStyle = BorderStyle.None;
            txtBuscar.Font = Tema.Fuente(10.5f);
            txtBuscar.BackColor = Color.White;
            txtBuscar.ForeColor = Tema.Gris;
            txtBuscar.Text = TextoBuscar;
            txtBuscar.Location = new Point(16, 10);
            txtBuscar.Width = 220;
            txtBuscar.Enter += (s, e) =>
            {
                if (txtBuscar.Text == TextoBuscar)
                {
                    txtBuscar.Text = "";
                    txtBuscar.ForeColor = Tema.Oscuro;
                }
                marcoBuscar.ColorBorde = Tema.Rosa;
                marcoBuscar.Invalidate();
            };
            txtBuscar.Leave += (s, e) =>
            {
                if (txtBuscar.Text.Trim() == "")
                {
                    txtBuscar.Text = TextoBuscar;
                    txtBuscar.ForeColor = Tema.Gris;
                }
                marcoBuscar.ColorBorde = Tema.RosaBorde;
                marcoBuscar.Invalidate();
            };
            txtBuscar.TextChanged += (s, e) => MostrarProductos();
            marcoBuscar.Controls.Add(txtBuscar);
            barra.Controls.Add(marcoBuscar);

            panelProductos.Dock = DockStyle.Fill;
            panelProductos.AutoScroll = true;
            panelProductos.BackColor = Tema.Fondo;
            panelProductos.Padding = new Padding(18, 0, 10, 10);

            centro.Controls.Add(panelProductos);
            centro.Controls.Add(barra);

            p.Controls.Add(centro);
            p.Controls.Add(izq);
            p.Controls.Add(der);
            centro.BringToFront();
            return p;
        }

        void FiltrarCategoria(string categoria)
        {
            categoriaActual = categoria;
            foreach (BotonRosa b in botonesCategoria)
            {
                bool activo = (string)b.Tag == categoria;
                b.ColorNormal = activo ? Tema.Rosa : Color.Transparent;
                b.ColorHover = activo ? Tema.RosaOscuro : Tema.RosaSuave;
                b.ColorTexto = activo ? Color.White : Tema.Oscuro;
                b.Font = Tema.Fuente(10.5f, activo ? FontStyle.Bold : FontStyle.Regular);
                b.Invalidate();
            }
            MostrarProductos();
        }

        void MostrarProductos()
        {
            string busqueda = txtBuscar.Text == TextoBuscar ? "" : txtBuscar.Text.Trim().ToLower();

            panelProductos.SuspendLayout();
            while (panelProductos.Controls.Count > 0)
                panelProductos.Controls[0].Dispose();

            int total = 0;
            foreach (Producto p in productos)
            {
                bool coincideCategoria = categoriaActual == "Todas" || p.Categoria == categoriaActual;
                bool coincideTexto = busqueda == "" || p.Nombre.ToLower().Contains(busqueda);
                if (coincideCategoria && coincideTexto)
                {
                    panelProductos.Controls.Add(CrearTarjetaProducto(p));
                    total++;
                }
            }

            if (total == 0)
            {
                panelProductos.Controls.Add(new Label
                {
                    Text = "No se encontraron productos.",
                    Font = Tema.Fuente(11),
                    ForeColor = Tema.Gris,
                    AutoSize = true,
                    Margin = new Padding(10, 20, 0, 0)
                });
            }
            panelProductos.ResumeLayout();

            lblTitulo.Text = categoriaActual == "Todas" ? "Todos los productos" : categoriaActual;
            lblResultados.Text = total + (total == 1 ? " producto" : " productos");
        }

        Control CrearTarjetaProducto(Producto p)
        {
            PanelRedondeado t = new PanelRedondeado
            {
                Size = new Size(200, 300),
                Radio = 16,
                ColorFondo = Color.White,
                Margin = new Padding(7)
            };

            Control imagen;
            if (p.Foto != null)
            {
                imagen = new PictureBox
                {
                    Image = p.Foto,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Tema.RosaSuave
                };
            }
            else
            {
                imagen = new Label
                {
                    Text = p.Icono,
                    Font = Tema.Emoji(48),
                    ForeColor = Tema.Rosa,
                    BackColor = Tema.RosaSuave,
                    TextAlign = ContentAlignment.MiddleCenter
                };
            }
            imagen.Location = new Point(10, 10);
            imagen.Size = new Size(175, 150);
            t.Controls.Add(imagen);

            Tema.Etiqueta(t, p.Categoria.ToUpper(), Tema.Fuente(8, FontStyle.Bold), Tema.Rosa, 12, 168, 170, 18);
            Tema.Etiqueta(t, p.Nombre, Tema.Fuente(11, FontStyle.Bold), Tema.Oscuro, 12, 186, 170, 26);
            Tema.Etiqueta(t, "RD$ " + p.Precio.ToString("N0"), Tema.Fuente(13, FontStyle.Bold), Tema.Oscuro, 12, 212, 170, 30);

            BotonRosa b = new BotonRosa
            {
                Text = "Agregar al carrito",
                Location = new Point(12, 248),
                Size = new Size(171, 40)
            };
            b.Click += (s, e) => AgregarAlCarrito(p);
            t.Controls.Add(b);

            return t;
        }

        void ListaCarrito_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= carrito.Count) return;
            Producto p = carrito[e.Index];
            bool seleccionado = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush b = new SolidBrush(seleccionado ? Tema.RosaClaro : Tema.Fondo))
                e.Graphics.FillRectangle(b, e.Bounds);

            Rectangle rNombre = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 96, e.Bounds.Height);
            Rectangle rPrecio = new Rectangle(e.Bounds.Right - 90, e.Bounds.Y, 84, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, p.Nombre, fuenteItem, rNombre, Tema.Oscuro,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(e.Graphics, "RD$ " + p.Precio.ToString("N0"), fuentePrecioItem, rPrecio, Tema.Rosa,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }

        void AgregarAlCarrito(Producto p)
        {
            carrito.Add(p);
            ActualizarCarrito();
            listaCarrito.TopIndex = Math.Max(0, listaCarrito.Items.Count - 1);
        }

        void ActualizarCarrito()
        {
            listaCarrito.BeginUpdate();
            listaCarrito.Items.Clear();
            foreach (Producto p in carrito)
                listaCarrito.Items.Add(p);
            listaCarrito.EndUpdate();

            decimal total = carrito.Sum(x => x.Precio);
            lblCantidad.Text = carrito.Count + (carrito.Count == 1 ? " artículo" : " artículos");
            lblTotal.Text = "RD$ " + total.ToString("N0");
        }

        void BtnFinalizar_Click(object sender, EventArgs e)
        {
            if (carrito.Count == 0)
            {
                MessageBox.Show("Tu carrito está vacío.", "Madelin Fashion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal total = carrito.Sum(x => x.Precio);
            DialogResult r = MessageBox.Show(
                "Artículos: " + carrito.Count + "\nTotal a pagar: RD$ " + total.ToString("N0") + "\n\n¿Confirmar compra?",
                "Finalizar compra", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                carrito.Clear();
                ActualizarCarrito();
                MessageBox.Show("¡Gracias por tu compra! ♥", "Madelin Fashion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        void BtnVaciar_Click(object sender, EventArgs e)
        {
            if (carrito.Count == 0) return;
            if (MessageBox.Show("¿Vaciar el carrito?", "Madelin Fashion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                carrito.Clear();
                ActualizarCarrito();
            }
        }
    }
}