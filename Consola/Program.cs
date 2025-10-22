using Dominio;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.ExceptionServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Consola
{
    internal class Program
    {
        static Sistema miSistema;
        static void Main(string[] args)
        {
            miSistema = Sistema.Instancia;
            string opcion = string.Empty;
            bool seguir = true;
            while (seguir)
            {
                MostrarMenu();
                opcion = PedirPalabra("Ingrese una opcion");
                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        AltaAnimal();
                        break;
                    case "2":
                        Console.Clear();
                        MostrarTodosLosAnimales();
                        break;
                    case "3":
                        Console.Clear();
                        SolicitarNuevoPrecioLana();
                        break;
                    case "4":
                        Console.Clear();
                        MostrarPotreros();
                        break;
                    case "0":
                        seguir = false;
                        Console.WriteLine("Saliendo ...");
                        break;
                    default:
                        MostrarError("Debe seleccionar una opcion valida");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Potreros ---Inicio---
        static void MostrarPotreros()
        {
            List<Potrero> potreros = miSistema.Potreros;
            int cantHecPotrero = PedirNumero("Ingrese cantidad de hectareas a buscar");
            int cantAnimalesPotrero = PedirNumero("Intgrese la cantidad de animales");
            if (potreros.Count == 0) MostrarError("No existen Potreros en el sistema");
            else
            {
                foreach (Potrero potrero in potreros)
                {
                    if (cantHecPotrero < potrero.Hectareas && cantAnimalesPotrero < potrero.CantidadAnimales)
                    {

                        Console.WriteLine($"Identificado :{potrero.Identificador} - Descripción: {potrero.Descripcion} - Hectáreas: {potrero.Hectareas} - Capacidad máxima: {potrero.CantidadAnimales}");
                    }
                }
            }
            Console.ReadKey();
        }

        // Potreros ---Fin---

        // Animales ---Inicio---
        static void AltaAnimal()
        {
            string idCaravana = PedirPalabra("Ingrese la caravana de 8 digitos");
            Sexo sexo = PedirSexo();
            string raza = PedirPalabra("Ingrese la raza");
            DateTime fechaNac = PedirFecha("Ingrese fecha de nacimiento");
            double costoAlimentacion = PedirNumero("Ingrese costo de alimentacion");
            double costoAdquisicion = PedirNumero("Ingrese costo de adquisicion");
            int pesoActual = PedirNumero("Ingrese peso actual");
            bool hibrido = PedirBooleano("Es hibrido?");
            bool estaEnPotrero = false;
            Animal a = miSistema.ObtenerAnimalPorCaravana(idCaravana);
            bool opcionTipo = false;
            try
            {
                while (!opcionTipo)
                {
                    int tipoAnimal = PedirNumero("1- Alta Ovino o 2- Alta Bovino");
                    if (tipoAnimal == 1)
                    {
                        int pesoLana = PedirNumero("Ingrese el peso de lana");
                        if (a != null) throw new Exception("El animal con esa caravana ya existe");
                        Ovino o1 = new Ovino(idCaravana, sexo, raza, fechaNac, costoAlimentacion, costoAdquisicion, pesoActual, hibrido, estaEnPotrero, pesoLana);
                        miSistema.AltaAnimal(o1);
                        MostrarExito("Animal dado de alta correctamente");
                        opcionTipo = true;
                    }
                    else if (tipoAnimal == 2)
                    {
                        TipoAlimento alimento = PedirTipo();
                        if (a != null) throw new Exception("El animal con es acaravana ya existe");
                        Bovino b1 = new Bovino(idCaravana, sexo, raza, fechaNac, costoAlimentacion, costoAdquisicion, pesoActual, hibrido, estaEnPotrero, alimento);
                        miSistema.AltaAnimal(b1);
                        MostrarExito("Animal dado de alta correctamente");
                        opcionTipo = true;
                    }
                    else { MostrarError("Ingrese una opcion correcta"); }
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
            Console.ReadKey();
        }
        static void MostrarTodosLosAnimales()
        {
            List<Animal> misAnimales = miSistema.Animales;
            if (misAnimales.Count == 0)
            {
                MostrarError("No existen Animales en el sistema");
            }
            else
            {
                foreach (Animal ani in misAnimales)
                {
                    Console.WriteLine(ani);
                }
            }
            Console.ReadKey();
        }
        public static void SolicitarNuevoPrecioLana()
        {
            double nuevoValor = PedirNumero("Ingrese el nuevo valor por kg de lana");
            Ovino.ModificarPrecioLana(nuevoValor);
            Console.WriteLine($"El nuevo precio de lana es: {nuevoValor}");
            Console.ReadKey();
        }
        // Metodos de Menu, de pedir numero, palabra y bool, error y exito
        static void MostrarMenu()
        {
            Console.Clear();
            MostrarBienvenida();
            Console.WriteLine();
            Console.WriteLine("MENU");
            Console.WriteLine("1 - Alta Animal");
            Console.WriteLine("2 - Listado de Animales");
            Console.WriteLine("3 - Modificar precio de lana");
            Console.WriteLine("4 - Mostrar Potreros segun caracteristicas");
            Console.WriteLine("0 - Salir");
        }

        static void MostrarBienvenida()
        {
            UltimateMessageColorStarterKit("***************************************", ConsoleColor.Cyan, ConsoleColor.Gray);
            UltimateMessageColorStarterKit("**********    OBLIGATORIO    **********", ConsoleColor.Cyan, ConsoleColor.Gray);
            UltimateMessageColorStarterKit("***************************************", ConsoleColor.Cyan, ConsoleColor.Gray);
        }
        static void UltimateMessageColorStarterKit(string mensaje, ConsoleColor color1, ConsoleColor color2)
        {
            Console.ForegroundColor = color1;
            Console.WriteLine(mensaje);
            Console.ForegroundColor = color2;
        }
        static string PedirPalabra(string mensaje)
        {
            bool exito = false;

            string ingreso = "";
            while (!exito)
            {
                Console.WriteLine(mensaje);
                ingreso = Console.ReadLine();
                if (!string.IsNullOrEmpty(ingreso))
                {
                    exito = true;
                }
                else { MostrarError("No puede ser vacio."); }
            }
            return ingreso;
        }
        static int PedirNumero(string mensaje)
        {
            bool exito = false;
            int numero = 0;
            while (!exito)
            {
                Console.WriteLine(mensaje);
                exito = int.TryParse(Console.ReadLine(), out numero);
                if (!exito)
                {
                    MostrarError("ERROR: Debe ingresar solo numeros.");
                }
            }
            return numero;
        }
        static DateTime PedirFecha(string mensaje)
        {
            bool exito = false;
            DateTime fecha = new DateTime();
            while (!exito)
            {
                Console.WriteLine($"{mensaje} (dd/MM/yyyy):");
                exito = DateTime.TryParse(Console.ReadLine(), out fecha);
                if (!exito)
                {
                    MostrarError("ERROR: Debe ingresar una fecha con el formato dado.");
                }
            }
            return fecha;
        }

        static bool PedirBooleano(string mensaje)
        {
            bool exito = false;
            bool retorno = false;
            while (!exito)
            {
                Console.WriteLine($"{mensaje} [S/N]:");
                string ingreso = Console.ReadLine();
                switch (ingreso.ToUpper())
                {
                    case "S":
                        retorno = true;
                        exito = true;
                        break;
                    case "N":
                        retorno = false;
                        exito = true;
                        break;
                    default:
                        MostrarError("Opcion invalida");
                        break;
                }
            }
            return retorno;
        }

        static void MostrarError(string error)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(error);
            Console.ForegroundColor = ConsoleColor.Gray;
        }
        static void MostrarExito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(mensaje);
            Console.ForegroundColor = ConsoleColor.Gray;
        }
        public static TipoAlimento PedirTipo()
        {
            bool exito = false;
            TipoAlimento tipo = new TipoAlimento();

            while (!exito)
            {
                Console.WriteLine("Seleccione un tipo:");
                foreach (int valor in TipoAlimento.GetValues(typeof(TipoAlimento)))
                {
                    Console.WriteLine($"{valor} - {(TipoAlimento)valor}");
                }

                bool numeroOk = int.TryParse(Console.ReadLine(), out int opcionInt);

                if (numeroOk && Enum.IsDefined(typeof(TipoAlimento), opcionInt))
                {
                    tipo = (TipoAlimento)opcionInt;
                    exito = true;
                }
                else
                {
                    MostrarError("ERROR: Debe ingresar una opcion valida.");
                }
            }

            return tipo;
        }
        public static Sexo PedirSexo()
        {
            bool exito = false;
            Sexo tipo = new Sexo();
            while (!exito)
            {
                Console.WriteLine("Seleccione un tipo:");
                foreach (int valor in Sexo.GetValues(typeof(Sexo)))
                {
                    Console.WriteLine($"{valor} - {(Sexo)valor}");
                }
                bool numeroOk = int.TryParse(Console.ReadLine(), out int opcionInt);
                if (numeroOk && Enum.IsDefined(typeof(Sexo), opcionInt))
                {
                    tipo = (Sexo)opcionInt;
                    exito = true;
                }
                else
                {
                    MostrarError("ERROR: Debe ingresar una opcion valida.");
                }
            }
            return tipo;
        }
    }
}
