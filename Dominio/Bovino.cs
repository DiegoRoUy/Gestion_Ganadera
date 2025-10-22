using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Bovino : Animal, IValidable
    {
        private TipoAlimento _tipoAlimentacion;
        private static double s_precioKgEnPie = 20;

        public Bovino(string idCaravana, Sexo sexo, string raza, DateTime fechaNac, double costoAlimentacion, double costoAdquisicion, int pesoActual, bool hibrido, bool estaEnPotrero, TipoAlimento tipoAlimento) : base(idCaravana, sexo, raza, fechaNac, costoAlimentacion, costoAdquisicion, pesoActual, hibrido, estaEnPotrero)
        {
            _tipoAlimentacion = tipoAlimento;

        }
        public void Validar()
        {
            base.Validar();
            ValidarPrecioEnPie();
        }
        private void ValidarPrecioEnPie()
        {
            if (s_precioKgEnPie < 0) throw new Exception("El precio tiene que ser mayor a 0");
        }
        public override double CalcularPrecioCrianza()
        {
            double precio = base.CalcularPrecioCrianza();

            return precio;
        }
        public override double CalculoPrecioPotencialVenta()
        {
            double precioVenta = 0;
            if (_tipoAlimentacion == TipoAlimento.Grano) precioVenta = (_pesoActual * s_precioKgEnPie) * 1.3;
            else { precioVenta = _pesoActual * s_precioKgEnPie; }
            if (Sexo == Sexo.Hembra) precioVenta *= 1.10;
            else { precioVenta = _pesoActual * s_precioKgEnPie; }

            return precioVenta;
        }

        public override string Tipo()
        {
            return "Bovino";
        }
    }
}
