

using System.Collections.Generic; // Asegúrate de tener este using
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_ColmanNicolas.ViewModels;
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
        List<Producto> productosBD = productoRepository.ListarProductos();

        List<ProductoViewModel> productosVM = productosBD
        .Select(p => new ProductoViewModel(p)) 
        .ToList();

        return View(productosVM);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        Producto productoBD = productoRepository.BuscarProductoPorId(id);

        if (productoBD == null)
        {
            TempData["MensajeError"] = $"El producto no se encuentra registrado en la base de datos";
            return RedirectToAction(nameof(Index));
        }

        ProductoViewModel productoVM = new ProductoViewModel(productoBD);
        return View(productoVM);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ProductoViewModel());
    }
    [HttpPost]
    public IActionResult Create(ProductoViewModel productoVM)
    {
        if (!ModelState.IsValid)
        {
            return View(productoVM);
        }

        Producto nuevoProducto = new Producto(productoVM.Descripcion, productoVM.Precio);

        productoRepository.InsertarProducto(nuevoProducto);

        return RedirectToAction(nameof(Index));

    }


    [HttpGet]
    public IActionResult EditForm(int id)
    {
        Producto producto = productoRepository.BuscarProductoPorId(id);
        if (producto == null)
        {
            TempData["MensajeError"] = $"Producto de ID '{id}' no pudo ser encontrado para actualizarse!";
            return RedirectToAction(nameof(Index));
        }
        ProductoViewModel productoVM = new ProductoViewModel(producto);
        return View(productoVM);
    }
    [HttpPost]
    public IActionResult EditForm(int idProducto, string descripcion, double precio)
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


    [HttpGet]
    public IActionResult AccesoDenegado()
    {
        return View();
    }
}