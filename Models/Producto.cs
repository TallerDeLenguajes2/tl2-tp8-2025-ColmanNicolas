
namespace TP7.Models
{
    public class Producto
    {

        public int idProducto { get; set; }
        public string descripcion { get; set; }
        public double precio { get; set; }


        public Producto(string desc, double prec)
        {
            this.idProducto = 0;
            this.descripcion = desc;
            this.precio = prec;
        }

        public Producto(int id, string desc, double prec)
        {
            this.idProducto = id;
            this.descripcion = desc;
            this.precio = prec;
        }
        public double ObtenerPrecio()
        {
            return this.precio;
        }

    }
}