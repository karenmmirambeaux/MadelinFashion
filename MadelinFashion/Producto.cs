using System.Drawing;

namespace MadelinFashion
{
    public class Producto
    {
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public string Categoria { get; set; }
        public string Icono { get; set; }
        public Image Foto { get; set; }

        public Producto(string nombre, decimal precio, string categoria, string icono, string archivoImagen)
        {
            Nombre = nombre;
            Precio = precio;
            Categoria = categoria;
            Icono = icono;
            Foto = Tema.CargarImagen(archivoImagen);
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}