
using Microsoft.AspNetCore.Mvc;
using TP7.Models;
using TP7.Repositorios;

public class PresupuestosController : Controller
{
    private readonly PresupuestosRepository presupuestosRepository;
    public PresupuestosController()
    {
        presupuestosRepository = new PresupuestosRepository();
    }

    [HttpGet]
    public IActionResult Index()
    {
        List<Presupuesto> presupuestos = presupuestosRepository.ListarPresupuestos();
        return View(presupuestos);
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

