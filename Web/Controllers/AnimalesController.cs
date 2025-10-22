using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class AnimalesController : Controller
    {
        Sistema miSistema = Sistema.Instancia;

        [HttpGet]
        public IActionResult Alta()
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Capataz")
            {
                return View("NoAutorizado");
            }            
            return View();
        }

        [HttpPost]// El capataz puede dar de alta un bovino
        public IActionResult ProcesarAltaBovino(string caravana, Sexo sexo, string raza, DateTime fechaNac, double costoAlimentacion, double costoAdquisicion, int pesoActual, bool hibrido, TipoAlimento tipoAlimentacion)
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Capataz")
            {
                return View("NoAutorizado");
            }
            try
            {
                if (string.IsNullOrEmpty(caravana) || string.IsNullOrEmpty(raza) || costoAlimentacion <= 0 || costoAdquisicion <= 0 || pesoActual <= 0 || fechaNac == DateTime.MinValue) throw new Exception("Completar todos los campos");
                Animal a = new Bovino(caravana, sexo, raza, fechaNac, costoAlimentacion, costoAdquisicion, pesoActual, hibrido, false, tipoAlimentacion);
                miSistema.AltaAnimal(a);
                ViewBag.Exito = "Animal dado de alta de manera correcta";
            }
            catch (Exception ex)
            {
                string fechaTexto = fechaNac.ToString("dd-MM-yyyy");
                ViewBag.Error = ex.Message;
                ViewBag.Caravana = caravana;
                ViewBag.Sexo = (int)sexo;
                ViewBag.Raza = raza;
                ViewBag.Fecha = fechaTexto;
                ViewBag.CostoAlimentacion = costoAlimentacion;
                ViewBag.CostoAdquisicion = costoAdquisicion;
                ViewBag.PesoActual = pesoActual;
                ViewBag.Hibrido = hibrido;
                ViewBag.TipoAlimentacion = (int)tipoAlimentacion;
            }
            return View("Alta");
        }

        [HttpGet]
        public IActionResult Listado()
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Capataz")
            {
                return View("NoAutorizado");
            }
            ViewBag.Animales = miSistema.Animales;
            if (TempData["Error"] != null) ViewBag.Error = TempData["Error"];
            if (TempData["Exito"] != null) ViewBag.Exito = TempData["Exito"];
            return View();
        }

        [HttpGet]
        public IActionResult ListadoPorPesoYTipo(int peso, string tipo)// El capataz podra ver dado un peso y un tipo el listado de los animales del tipo seleccionado y con mas peso del ingresado
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Capataz")
            {
                return View("NoAutorizado");
            }
            if (tipo != null && tipo != "Seleccione" && peso >= 0)
            {
                ViewBag.TipoSeleccionado = tipo;
                ViewBag.Peso = peso;
                ViewBag.Animales = miSistema.AnimalesPorTipoYPeso(tipo, peso);
                if (ViewBag.Animales.Count == 0)
                {
                    ViewBag.Error = $"No hay {tipo}s que pensen mas de {peso}kg";
                }
                else
                {
                    ViewBag.Exito = $"Lista de {tipo}s que pesan mas de {peso}kg";
                }
            }
            else
            {
                if (peso < 0)
                {
                    ViewBag.Error = "El peso no puede ser negativo";
                    ViewBag.Animales = miSistema.Animales;
                }
                else
                {
                    ViewBag.Error = "Seleccione un tipo de animal";
                    ViewBag.Animales = miSistema.Animales;
                }
            }
            return View("Listado");
        }

        [HttpGet]
        public IActionResult RegistrarVacunacion()
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Peon")
            {
                return View("NoAutorizado");
            }
            ViewBag.Animales = miSistema.Animales;
            ViewBag.Vacunas = miSistema.Vacunas;

            return View();
        }

        [HttpPost]
        public IActionResult RegistrarVacunacion(string caravana, string vacuna, DateTime fecha)//Para que un peon registre una vacuna
        {
            if (HttpContext.Session.GetString("rol") == null || HttpContext.Session.GetString("rol") != "Peon")
            {
                return View("NoAutorizado");
            }
            try
            {

                if (string.IsNullOrEmpty(caravana) || string.IsNullOrEmpty(vacuna) || fecha <= new DateTime(1900, 01, 01)) throw new Exception("Datos incorrectos");
                miSistema.AgregarVacunaAAnimal(caravana, miSistema.PrecargaParaPrecargaAnimalVacuna(vacuna, fecha));
                ViewBag.Exito = $"Vacuna registrada al animal {caravana}";
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            ViewBag.Animales = miSistema.Animales;
            ViewBag.Vacunas = miSistema.Vacunas;
            return View("RegistrarVacunacion");
        }

        /* [HttpGet]
         public IActionResult RegistrarVacunacionDesdeListado(string caravana)
         {


             ViewBag.Vacunas = miSistema.Vacunas;
             ViewBag.Caravana = caravana;
             return View();
         }
         [HttpPost]
         public IActionResult RegistrarVacunacionDesdeListado(string caravana, string vacuna, DateTime fecha)
         {
             try
             {
                 if (string.IsNullOrEmpty(caravana) || string.IsNullOrEmpty(vacuna) || fecha <= new DateTime(1900, 01, 01)) throw new Exception("Datos incorrectos");
                 miSistema.AgregarVacunaAAnimal(caravana, miSistema.PrecargaParaPrecargaAnimalVacuna(vacuna, fecha));
                 TempData["Exito"] = $"Vacuna registrada al animal {caravana}";
             }
             catch (Exception ex)
             {
                 TempData["Error"] = ex.Message;
             }            

             return RedirectToAction("Listado");
         }*/
    }


}
