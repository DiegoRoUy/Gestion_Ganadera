using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class UsuariosController : Controller
    {
        Sistema miSistema = Sistema.Instancia;

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LoginIngreso(string email, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password)) throw new Exception("Email o contraseña vacios");
                Empleado usu = miSistema.Login(email, password);
                if (usu == null) throw new Exception("Usuario o contraseña incorrecta");
                HttpContext.Session.SetString("Usuario", usu.Email); //Utilizando el SetString genero una variable global llamada Usuario con valor usu.Email
                HttpContext.Session.SetString("rol", usu.Tipo());//creo la variable global rol de valor usu.Tipo().
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Login");
            }
        }
        public IActionResult Logout()
        {
            if (HttpContext.Session.GetString("rol") == null)
            {
                return View("NoAutorizado");
            }           
            HttpContext.Session.Clear(); // clear borra las variables creadas con el Session
            return RedirectToAction("Index", "Home");
        }
    }
}
