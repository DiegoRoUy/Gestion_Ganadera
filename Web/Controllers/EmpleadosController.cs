using Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace Web.Controllers
{
    public class EmpleadosController : Controller
    {
        Sistema miSistema = Sistema.Instancia;

        [HttpGet]
        public IActionResult ListadoPeones()//Muestra el listado de los peones al capataz
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Capataz")
            {
                return View("NoAutorizado");
            }            
            ViewBag.Peones = miSistema.ListaPeones();
            return View();
        }

        [HttpGet]
        public IActionResult PerfilUsuario()//Ver los datos del perfil del peon que ingreso
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Peon")
            {
                return View("NoAutorizado");
            }
            Peon peon= miSistema.ObtenerPeonPorEmail(HttpContext.Session.GetString("Usuario"));
            ViewBag.Peon = peon;
            return View();
        }

        [HttpGet]
        public IActionResult Alta()
        {
            return View(new Peon());
        }

        [HttpPost]
        public IActionResult ProcesarAltaPeon(Peon p)
        {
            try
            {
                if (string.IsNullOrEmpty(p.Email) || string.IsNullOrEmpty(p.Contrasenia) || string.IsNullOrEmpty(p.Nombre)) throw new Exception("Hay datos incompletos");
                p.FechaDeIngreso = DateTime.Now.Date;
                miSistema.AltaEmpleado(p);
                ViewBag.Exito = "Se ha registrado correctamente";
                return View("Alta", new Peon());
            }
            catch (Exception ex)
            {
                ViewBag.Error= ex.Message;
                return View("Alta",p);
            }
        }

    }
}

