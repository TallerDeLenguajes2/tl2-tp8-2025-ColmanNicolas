
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using tl2_tp8_2025_ColmanNicolas.ViewModels;
using TP7.Models;
using TP7.Repositorios;

public class PresupuestosController : Controller
{
    private readonly PresupuestosRepository presupuestosRepository;
    private readonly ProductoRepository productoRepository;
    public PresupuestosController()
    {
        presupuestosRepository = new PresupuestosRepository();
        productoRepository = new ProductoRepository();
    }

    [HttpGet]
    public IActionResult AccesoDenegado()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult Index()
    {
        List<Presupuesto> presupuestos = presupuestosRepository.ListarPresupuestos();

        return View(presupuestos);
    }

    [HttpGet]
    public IActionResult CargarProductos(int id)
    {
        // Obtener la lista de productos
        var todosLosProductos = productoRepository.ListarProductos();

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
        ModelState.Remove("ListaProductos");
        if (!ModelState.IsValid)
        {
            var todosLosProductos = productoRepository.ListarProductos();

            // 1.a. Protección de nulidad: Garantizar que haya una lista vacía si la DB no devuelve nada.
            var productosParaLista = (IEnumerable<object>)todosLosProductos ?? new List<object>();

            // 1.b. Recargar la SelectList usando los nombres CORRECTOS
            // (Asumo 'idProducto' y 'descripcion' son los nombres de las propiedades en tu clase Producto)
            viewModel.ListaProductos = new SelectList(
                productosParaLista,
                "idProducto",
                "descripcion"); // <-- Asegúrate de que esta coincidencia es 100% correcta

            // 1.c. Retornar la vista
            return View("AgregarProductoAPresupuesto", viewModel);
        }

        // --- Lógica de guardado (solo si es válido) ---
        int idPresupuesto = viewModel.IdPresupuesto;
        int idProducto = viewModel.IdProductoSeleccionado;
        int cantidad = viewModel.Cantidad;

        // Obtener el producto completo para crear el detalle
        Producto prod = productoRepository.BuscarProductoPorId(idProducto);

        // El objeto 'prod' NO debe ser null aquí. Si lo es,
        // la línea de abajo fallará con NullReferenceException.
        PresupuestoDetalle presupuestoDetalle = new PresupuestoDetalle(prod, cantidad);

        presupuestosRepository.AgregarProductoAlPresupuesto(idPresupuesto, presupuestoDetalle);

        return RedirectToAction("Detalles", new { id = idPresupuesto });
    }


    [HttpGet]
    public IActionResult Detalles(int id)
    {

        Presupuesto presupuesto = presupuestosRepository.BuscarPresupuestoPorId(id);

        return View(presupuesto);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Presupuesto nuevoPresupuesto)
    {

        this.presupuestosRepository.InsertarPresupuesto(nuevoPresupuesto);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        Presupuesto presupuesto = presupuestosRepository.BuscarPresupuestoPorId(id);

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
        Presupuesto presupuestoEditable = presupuestosRepository.BuscarPresupuestoPorId(presupuesto.idPresupuesto);
        if (presupuestoEditable == null)
        {
            return NotFound();
        }
        else
        {
            presupuestoEditable.nombreDestinatario = presupuesto.nombreDestinatario;
            presupuestoEditable.FechaCreacion = presupuesto.FechaCreacion;
            this.presupuestosRepository.EditarPresupuesto(presupuestoEditable);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Delete(int id)
    {
        Presupuesto presupuesto = presupuestosRepository.BuscarPresupuestoPorId(id);

        if (presupuesto == null)
        {
            return NotFound();
        }
        else
        {
            presupuestosRepository.EliminarPresupuesto(id);
        }
        return RedirectToAction(nameof(Index));
    }
}

