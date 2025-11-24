

using Microsoft.AspNetCore.Mvc;
using TP7.Models;
using TP7.Repositorios;

public class ProductosController : Controller
{
    private readonly ProductoRepository productoRepository;
    public ProductosController()
    {
        productoRepository = new ProductoRepository();
    }

    [HttpGet]
    public IActionResult Index()
    {
        List<Producto> productos = productoRepository.ListarProductos();
        return View(productos);
    }
    
    [HttpGet]
    public IActionResult Details(int id)
    {
        Producto producto = productoRepository.BuscarProductoPorId(id);
        return View(producto);
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(string descripcion, int precio)
    {
        Producto nuevoProducto = new Producto(descripcion, precio);
        productoRepository.InsertarProducto(nuevoProducto);
        return RedirectToAction(nameof(Index));

    }


    [HttpGet]
    public IActionResult EditForm(int id)
    {
        Producto producto = productoRepository.BuscarProductoPorId(id);
        return View(producto);
    }
    [HttpPost]
    public IActionResult EditForm(int idProducto, string descripcion, int precio)
    {
        Producto producto = productoRepository.BuscarProductoPorId(idProducto);

        if (producto == null)
        {
            return NotFound();
        }
        producto.descripcion = descripcion;
        producto.precio = precio;

        productoRepository.ActualizarProducto(idProducto, producto);

        return RedirectToAction(nameof(Index));

    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        int respuesta = productoRepository.EliminarProducto(id);
        if (respuesta > 0)
        {
            TempData["MensajeExito"] = $"Producto de ID '{id}' eliminado correctamente!";

        }
        else
        {
            TempData["MensajeError"] = $"Producto de ID '{id}' no pudo ser eliminado!";
        }

        return RedirectToAction(nameof(Index));
    }

}