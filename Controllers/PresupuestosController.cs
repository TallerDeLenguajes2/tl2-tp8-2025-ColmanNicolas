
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

}