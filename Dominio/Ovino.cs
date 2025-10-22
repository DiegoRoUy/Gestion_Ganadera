using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Ovino : Animal, IValidable
    {

        private int _pesoLana;
        private static double s_precioPorKg = 150;
        private static double s_precioAnimal = 200;

        public Ovino(string idCaravana, Sexo sexo, string raza, DateTime fechaNac, double costoAlimentacion, double costoAdquisicion, int pesoActual, bool hibrido, bool estaEnPotrero, int pesoLana) : base(idCaravana, sexo, raza, fechaNac, costoAlimentacion, costoAdquisicion, pesoActual, hibrido, estaEnPotrero)
        {
            _pesoLana = pesoLana;
          
        }

        public override void Validar()
        {
            base.Validar();
            ValidarpesoLana();
            ValidarPrecioLana();
            ValidarPrecioAnimal();
        }
        public static double PrecioLana
        {
            get { return s_precioPorKg; }
        }
        public static double PrecioAnimal
        {
            get { return s_precioAnimal; }
        }

        private void ValidarpesoLana()
        {
            if (_pesoLana < 0) throw new Exception("El peso tiene que ser mayor a 0");
        }
        private void ValidarPrecioLana()
        {
            if (s_precioPorKg < 0) throw new Exception("El precio tiene que ser mayor a 0");
        }
        private void ValidarPrecioAnimal()
        {
            if (s_precioAnimal < 0) throw new Exception("El precio tiene que ser mayor a 0");
        }
        public static void ModificarPrecioLana(double nuevoValor)
        {           
            if (nuevoValor <= 0) throw new Exception("El precio no puede ser negativo");
            s_precioPorKg = nuevoValor;
        }
        public static void ModificarPrecioAnimal(double nuevoValor)
        {         
            if (nuevoValor <= 0) throw new Exception("El precio no puede ser negativo");
            s_precioAnimal = nuevoValor;
        }
        public override double CalcularPrecioCrianza()
        {
            double precio = base.CalcularPrecioCrianza();
            return precio;

        }
        public override double CalculoPrecioPotencialVenta()
        {
            double precioVenta; 
            if(_hibrido) precioVenta = (_pesoLana * s_precioPorKg + s_precioAnimal * _pesoActual)*0.95;
            else { precioVenta = _pesoLana * s_precioPorKg + s_precioAnimal * _pesoActual; }            

            return precioVenta;
        }
        public override string Tipo()
        {
            return "Ovino";
        }
    }
}
