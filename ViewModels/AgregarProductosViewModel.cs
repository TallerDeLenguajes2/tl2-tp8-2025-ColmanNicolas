using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

using TP7.Models;

namespace tl2_tp8_2025_ColmanNicolas.ViewModels;

public class AgregarProductosViewModel
{

    public int IdPresupuesto { get; set; }

    [Display(Name = "Producto")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    
    public int IdProductoSeleccionado { get; set; }


    [Required(ErrorMessage = "La {0} es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
    public int Cantidad { get; set; }


    public SelectList ListaProductos { get; set; }

public AgregarProductosViewModel() { }
}