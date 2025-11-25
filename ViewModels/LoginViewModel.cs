using System.ComponentModel.DataAnnotations;

namespace tl2_tp8_2025_ColmanNicolas.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")] 
        public string UserName { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")] 
        public string Password { get; set; }

        public string ErrorMessage { get; set; }
        
        public LoginViewModel() { }
    }
}