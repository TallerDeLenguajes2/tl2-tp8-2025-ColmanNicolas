using System.ComponentModel.DataAnnotations;
using System;

namespace tl2_tp8_2025_ColmanNicolas.ViewModels;

public class PresupuestoViewModel
{

    public int IdPresupuesto { get; set; }

    public DateOnly FechaCreacion { get; set; }

    // Validación: Requerido
    [Display(Name = "Nombre o Email del Destinatario")]
    [Required(ErrorMessage = "El nombre o email es obligatorio.")]
    // Opcional: Se puede añadir la validación de formato de email si se opta por guardar el mail.
    // [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    public string NombreDestinatario { get; set; }
}