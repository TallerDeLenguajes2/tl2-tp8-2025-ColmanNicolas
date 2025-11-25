

using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_ColmanNicolas.Interfaces;
using tl2_tp8_2025_ColmanNicolas.ViewModels;

namespace tl2_tp8_2025_ColmanNicolas.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAuthenticationService _authenticationService;

        public LoginController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (string.IsNullOrEmpty(model.UserName) || string.IsNullOrEmpty(model.Password))
            {
                model.ErrorMessage = "Debe ingresar usuario y contraseña.";
                return View("Index", model);
            }
            if (_authenticationService.Login(model.UserName, model.Password))
            {
                return RedirectToAction("Index", "Home");
            }

            model.ErrorMessage = "Credenciales inválidas.";
            return View("Index", model);
        }

        public IActionResult Logout()
        {
            _authenticationService.Logout();
            return RedirectToAction("Index");
        }
    }
}
