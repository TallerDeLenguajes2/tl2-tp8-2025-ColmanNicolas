using System.ComponentModel.DataAnnotations;
using TP7.Models;
namespace tl2_tp8_2025_ColmanNicolas.ViewModels;

public class ProductoViewModel
{
    public int IdProducto { get; set; }


    [Display(Name = "Descripción del Producto")]
    [Required(ErrorMessage = "La descripcion es obligatoria.")]
    [StringLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres.")]
    [MinLength(10, ErrorMessage = "La descripción debe tener al menos 10 caracteres para ser válida.")]
    [RegularExpression(@"^[a-zA-Z0-9 ]+$", ErrorMessage = "Solo se permiten caracteres alfanuméricos.")]
    public string Descripcion { get; set; }

    [Display(Name = "Precio Unitario")]
    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser un valor positivo.")]
    public double Precio { get; set; }


    public ProductoViewModel() { }


    // 2. Constructor para Mapear desde la Entidad de Dominio (para GET Edit)
    public ProductoViewModel(Producto entidad)
    {
        IdProducto = entidad.idProducto;
        Descripcion = entidad.descripcion;
        Precio = entidad.precio;
    }

}