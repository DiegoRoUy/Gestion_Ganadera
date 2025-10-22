
using Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace Web.Controllers
{
    public class TareasController : Controller
    {
        Sistema miSistema = Sistema.Instancia;
             

        [HttpGet]
        public IActionResult Detalle(string email)
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Capataz")
            {
                return View("NoAutorizado");
            }
            ViewBag.Peon = miSistema.ObtenerPeonPorEmail(email);
            return View();
        }

        [HttpGet]
        public IActionResult AsignarTarea()
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Capataz")
            {
                return View("NoAutorizado");
            }
            ViewBag.Peones = miSistema.ListaPeones();

            return View();
        }

        [HttpPost]
        public IActionResult AsignarTarea(string email, string descripcion, DateTime fechaTarea)
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Capataz")
            {
                return View("NoAutorizado");
            }
            ViewBag.Peones = miSistema.ListaPeones();
            try
            {
                if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(descripcion))
                {
                    Tarea t = new Tarea(descripcion, fechaTarea, false, new DateTime(), "");
                    miSistema.AgregarTareaAPeon(email, t);
                    ViewBag.Exito = ("Tarea asignada correctamente");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Email = email;
                ViewBag.Descripcion = descripcion;
                ViewBag.FechaTarea = fechaTarea;
            }
            return View("AsignarTarea");
        }

        [HttpGet]
        public IActionResult FinalizarTarea(int id)
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Peon")
            {
                return View("NoAutorizado");
            }
            ViewBag.Id = id;
          
            return View();
        }

        [HttpPost]
        public IActionResult FinalizarTarea(int id, string comentario, DateTime fechaFin)
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Peon")
            {
                return View("NoAutorizado");
            }        
            try
            {
                if (string.IsNullOrEmpty(comentario)) throw new Exception("Ingrese la descripcion de la finalizacion");
                if (fechaFin < DateTime.MinValue) throw new Exception("La fecha no puede estar vacia");
                miSistema.FinalizarTareaPeon(HttpContext.Session.GetString("Usuario"), id, comentario, fechaFin);
                TempData["Exito"] = "Tarea finalizada";
                return RedirectToAction("TareasIncompletas");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Comentario = comentario;
                ViewBag.FechaFin = fechaFin;
                ViewBag.Id = id;
                return View("FinalizarTarea");
            }
           
        }


        [HttpGet]
        public IActionResult TareasIncompletas()
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Peon")
            {
                return View("NoAutorizado");
            }
            string email = HttpContext.Session.GetString("Usuario");
            Peon p = miSistema.ObtenerPeonPorEmail(email);
            ViewBag.Peon = p.Email;
            ViewBag.Tareas = miSistema.ListadoTareasPendientesPorEmail(email);
            if (TempData["Exito"] != null) ViewBag.Exito = TempData["Exito"];
            return View("TareasIncompletas");
        }
    }
}
