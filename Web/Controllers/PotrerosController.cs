
using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class PotrerosController : Controller
    {
        Sistema miSistema = Sistema.Instancia;

        [HttpGet]
        public IActionResult Listado()
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Capataz")
            {
                return View("NoAutorizado");
            }
            
            List<Potrero> lista = miSistema.Potreros;
            lista.Sort();   // Ordeno la lista de Potreros de acuerdo al Icomparable capacidad max de cada potrero acendente y cantidad de animales desc.
            ViewBag.Potreros = lista;
            return View();
        }
        [HttpGet]
        public IActionResult AsignarAnimal()
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Capataz")
            {
                return View("NoAutorizado");
            }
            ViewBag.Animales = miSistema.ListaAnimalesLibre();
            ViewBag.Potreros = miSistema.Potreros;
            return View();
        }

        [HttpPost]
        public IActionResult AsignarAnimal(string caravana, int id)
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Capataz")
            {
                return View("NoAutorizado");
            }
            try
            {
                if (string.IsNullOrEmpty(caravana) || id <= 0) throw new Exception("Revisar los datos proporcionados");
                miSistema.AgregarAnimalAPotrero(caravana, id);
                ViewBag.Exito = "Animal asignado al potrero correctamente";
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;

            }
            ViewBag.Animales = miSistema.ListaAnimalesLibre();
            ViewBag.Potreros = miSistema.Potreros;
            return View("AsignarAnimal");
        }


    }
}
