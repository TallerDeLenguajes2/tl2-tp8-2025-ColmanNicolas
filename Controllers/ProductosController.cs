

using System.Collections.Generic; // Asegúrate de tener este using
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_ColmanNicolas.Interfaces;
using tl2_tp8_2025_ColmanNicolas.ViewModels;
using TP7.Models;
using TP7.Repositorios;

public class ProductosController : Controller
{
    private readonly IProductoRepository _productoRepository;
    private readonly IAuthenticationService _authService;

    public ProductosController(IProductoRepository prodRepo,
IAuthenticationService authService)
    {
        _productoRepository = prodRepo;
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        List<Producto> productosBD = _productoRepository.ListarProductos();

        List<ProductoViewModel> productosVM = productosBD
        .Select(p => new ProductoViewModel(p))
        .ToList();

        return View(productosVM);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {

        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        Producto productoBD = _productoRepository.BuscarProductoPorId(id);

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
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;
        return View(new ProductoViewModel());
    }
    [HttpPost]
    public IActionResult Create(ProductoViewModel productoVM)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        if (!ModelState.IsValid)
        {
            return View(productoVM);
        }

        Producto nuevoProducto = new Producto(productoVM.Descripcion, productoVM.Precio);

        _productoRepository.InsertarProducto(nuevoProducto);

        return RedirectToAction(nameof(Index));

    }


    [HttpGet]
    public IActionResult EditForm(int id)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        Producto producto = _productoRepository.BuscarProductoPorId(id);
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
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        Producto producto = _productoRepository.BuscarProductoPorId(idProducto);

        if (producto == null)
        {
            return NotFound();
        }
        producto.descripcion = descripcion;
        producto.precio = precio;

        _productoRepository.ActualizarProducto(idProducto, producto);

        return RedirectToAction(nameof(Index));

    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        int respuesta = _productoRepository.EliminarProducto(id);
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


    [HttpGet]
    private IActionResult CheckAdminPermissions()
    {
        // 1. No logueado? -> vuelve al login
        if (!_authService.IsAuthenticated())
        {
            return RedirectToAction("Index", "Login");
        }

        // 2. No es Administrador? -> Da Error
        if (!_authService.HasAccessLevel("Administrador"))
        {
            // Llamamos a AccesoDenegado (llama a la vista correspondiente de Productos)
            return RedirectToAction(nameof(AccesoDenegado));
        }
        return null; // Permiso concedido
    }

}