
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using tl2_tp8_2025_ColmanNicolas.Interfaces;
using tl2_tp8_2025_ColmanNicolas.ViewModels;
using TP7.Models;
using TP7.Repositorios;

public class PresupuestosController : Controller
{
    private readonly IPresupuestoRepository _presupuestosRepository;
    private readonly IProductoRepository _productoRepository;
    private IAuthenticationService _authService;
    public PresupuestosController(IPresupuestoRepository presRepo, IProductoRepository prodRepo, IAuthenticationService authService)
    {
        _presupuestosRepository = presRepo;
        _productoRepository = prodRepo;
        _authService = authService;
    }

    [HttpGet]
    public IActionResult AccesoDenegado()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Index()
    {

        if (!_authService.IsAuthenticated())
        {
            return RedirectToAction("Index", "Login");
        }

        if (_authService.HasAccessLevel("admin") ||
        _authService.HasAccessLevel("usuario"))
        {
            List<Presupuesto> presupuestos = _presupuestosRepository.ListarPresupuestos();
            return View(presupuestos);
        }
        else
        {
            return RedirectToAction("Index", "Login");
        }


    }

    [HttpGet]
    public IActionResult CargarProductos(int id)
    {

        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        // Obtener la lista de productos
        var todosLosProductos = _productoRepository.ListarProductos();

        var viewModel = new AgregarProductosViewModel
        {
            IdPresupuesto = id,

            // El constructor de SelectList necesita una IEnumerable<T> que no sea null.
            ListaProductos = new SelectList(
                todosLosProductos,
                "idProducto",
                "descripcion")
        };

        return View("AgregarProductoAPresupuesto", viewModel);
    }

    [HttpPost]
    public IActionResult GuardarProducto(AgregarProductosViewModel viewModel)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        ModelState.Remove("ListaProductos");
        if (!ModelState.IsValid)
        {
            var todosLosProductos = _productoRepository.ListarProductos();

            // 1.a. Protección de nulidad: Garantizar que haya una lista vacía si la DB no devuelve nada.
            var productosParaLista = (IEnumerable<object>)todosLosProductos ?? new List<object>();

            // 1.b. Recargar la SelectList usando los nombres CORRECTOS
            // (Asumo 'idProducto' y 'descripcion' son los nombres de las propiedades en tu clase Producto)
            viewModel.ListaProductos = new SelectList(
                productosParaLista,
                "idProducto",
                "descripcion"); // <-- Asegúrate de que esta coincidencia es 100% correcta

            return View("AgregarProductoAPresupuesto", viewModel);
        }

        // --- Lógica de guardado (solo si es válido) ---
        int idPresupuesto = viewModel.IdPresupuesto;
        int idProducto = viewModel.IdProductoSeleccionado;
        int cantidad = viewModel.Cantidad;

        // Obtener el producto completo para crear el detalle
        Producto prod = _productoRepository.BuscarProductoPorId(idProducto);

        // El objeto 'prod' NO debe ser null aquí. Si lo es,
        // la línea de abajo fallará con NullReferenceException.
        PresupuestoDetalle presupuestoDetalle = new PresupuestoDetalle(prod, cantidad);

        _presupuestosRepository.AgregarProductoAlPresupuesto(idPresupuesto, presupuestoDetalle);

        return RedirectToAction("Detalles", new { id = idPresupuesto });
    }


    [HttpGet]
    public IActionResult Detalles(int id)
    {
        var securityCheck = CheckUserOrAdminPermissions();
        if (securityCheck != null) return securityCheck;

        Presupuesto presupuesto = _presupuestosRepository.BuscarPresupuestoPorId(id);

        return View(presupuesto);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        return View();
    }

    [HttpPost]
    public IActionResult Create(Presupuesto nuevoPresupuesto)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        this._presupuestosRepository.InsertarPresupuesto(nuevoPresupuesto);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        Presupuesto presupuesto = _presupuestosRepository.BuscarPresupuestoPorId(id);

        if (presupuesto != null)
        {
            return View(presupuesto);
        }
        else
        {
            TempData["MensajeError"] = $"Presupuesto de ID '{id}' no pudo ser encontrado para actualizar!";

            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    public IActionResult Edit(Presupuesto presupuesto)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        Presupuesto presupuestoEditable = _presupuestosRepository.BuscarPresupuestoPorId(presupuesto.idPresupuesto);
        if (presupuestoEditable == null)
        {
            return NotFound();
        }
        else
        {
            presupuestoEditable.nombreDestinatario = presupuesto.nombreDestinatario;
            presupuestoEditable.FechaCreacion = presupuesto.FechaCreacion;
            this._presupuestosRepository.EditarPresupuesto(presupuestoEditable);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete()
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        return View();
    }
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var securityCheck = CheckAdminPermissions();
        if (securityCheck != null) return securityCheck;

        Presupuesto presupuesto = _presupuestosRepository.BuscarPresupuestoPorId(id);

        if (presupuesto == null)
        {
            return NotFound();
        }
        else
        {
            _presupuestosRepository.EliminarPresupuesto(id);
        }
        return RedirectToAction(nameof(Index));
    }

    private IActionResult CheckAdminPermissions()
    {
        // 1. No logueado? -> vuelve al login
        if (!_authService.IsAuthenticated())
        {
            return RedirectToAction("Index", "Login");
        }

        // 2. No es Administrador? -> Da Error
        if (!_authService.HasAccessLevel("admin"))
        {
            // Llamamos a AccesoDenegado (llama a la vista correspondiente de Productos)
            return RedirectToAction(nameof(AccesoDenegado));
        }
        return null; // Permiso concedido
    }
    private IActionResult CheckUserOrAdminPermissions()
    {
        // 1. No logueado? -> vuelve al login
        if (!_authService.IsAuthenticated())
        {
            return RedirectToAction("Index", "Login");
        }

        // 2. No es admin ni usuario? -> va a acceso denegado
        if (!_authService.HasAccessLevel("usuario") && !_authService.HasAccessLevel("admin"))
        {
            // Llamamos a AccesoDenegado (llama a la vista correspondiente de Productos)
            return RedirectToAction(nameof(AccesoDenegado));
        }
        return null; // Permiso concedido
    }

}

