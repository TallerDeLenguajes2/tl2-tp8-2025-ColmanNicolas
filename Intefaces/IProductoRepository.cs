
using TP7.Models;

namespace tl2_tp8_2025_ColmanNicolas.Interfaces
{
    public interface IProductoRepository
    {

        public void InsertarProducto(Producto producto);
        public void ActualizarProducto(int id, Producto producto);
        public List<Producto> ListarProductos();
        public Producto BuscarProductoPorId(int id);
        public int EliminarProducto(int id);

    }
}