using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public abstract class Animal : IValidable
    {
        protected string _idCaravana;
        protected Sexo _sexo;
        protected string _raza;
        protected DateTime _fechaNac;
        protected double _costoAlimentacion;
        protected double _costoAdquisicion;
        protected int _pesoActual;
        protected bool _hibrido;
        protected List<AnimalVacuna> _vacunas = new List<AnimalVacuna>();
        protected bool _estaEnPotrero;

        public Animal(string idCaravana, Sexo sexo, string raza, DateTime fechaNac, double costoAlimentacion, double costoAdquisicion, int pesoActual, bool hibrido, bool estaEnPotrero)
        {
            _idCaravana = idCaravana;
            _sexo = sexo;
            _raza = raza;
            _fechaNac = fechaNac;
            _costoAlimentacion = costoAlimentacion;
            _costoAdquisicion = costoAdquisicion;
            _pesoActual = pesoActual;
            _hibrido = hibrido;
            _estaEnPotrero = estaEnPotrero;
        }

        public Animal() { }
        public string Caravana
        {
            get { return _idCaravana; }
            set { _idCaravana = value; }
        }
        public Sexo Sexo
        {
            get { return _sexo; }
            set { _sexo = value; }
        }
        public string Raza
        {
            get { return _raza; }
            set { _raza = value; }
        }

        public DateTime FechaNacimiento
        {
            get { return _fechaNac; }
            set { _fechaNac = value; }
        }
        public double CostoAlimentacion
        {
            get { return _costoAlimentacion; }
            set { _costoAlimentacion = value; }
        }
        public double CostoAdquisicion
        {
            get { return _costoAdquisicion; }
            set { _costoAdquisicion = value; }
        }

        public int PesoKGAnimal
        {
            get { return _pesoActual; }
            set { _pesoActual = value; }
        }
        public bool Hibrido
        {
            get { return _hibrido; }
            set { _hibrido = value; }
        }
        public bool EstaEnPotrero
        {
            get { return _estaEnPotrero; }
            set { _estaEnPotrero = value; }

        }
        public virtual void Validar()
        {
            ValidarCaravana();
            ValidarRaza();
            ValidarCostoAdquisicion();
            ValidarCostoAlimentacion();
            ValidarPesoActual();
            ValidarFechaNac();          
        }
        private void ValidarCaravana()
        {
            if (string.IsNullOrEmpty(_idCaravana) || _idCaravana.Length != 8) throw new Exception("La caravana debe de tener 8 digitos");
        }    

        private void ValidarRaza()
        {
            if (string.IsNullOrEmpty(_raza)) throw new Exception("Debe de colocar la raza del animal");
        }
      
        private void ValidarCostoAlimentacion()
        {
            if (_costoAlimentacion < 0) throw new Exception("El costo de alimentación tiene que ser mayor a 0");
        }
        private void ValidarCostoAdquisicion()
        {
            if (_costoAdquisicion <= 0) throw new Exception("El costo de adqisicion tiene que ser mayor a 0");
        }
        private void ValidarPesoActual()
        {
            if (_pesoActual <= 0) throw new Exception("El peso tiene que ser mayor a 0");
        }
        private void ValidarFechaNac()
        {
            DateTime _fechaHoy = DateTime.Now.Date;
            DateTime _fechaMinima = new DateTime(1900, 01, 01);
            if (_fechaNac > _fechaHoy || _fechaNac <= _fechaMinima) throw new Exception("La fecha ingresada no puede ser posterior a hoy");
        }
        public override bool Equals(object obj)
        {
            Animal ani = obj as Animal;
            return ani != null && ani._idCaravana.Equals(this._idCaravana);
        }
        public override string ToString()
        {
            return $"Caravana: {_idCaravana} - Raza: {_raza} - Peso actual: {_pesoActual}  - Sexo: {_sexo}";

        }
        //Agrega vacuna al animal
        public void AgregarVacuna(AnimalVacuna unaVac)
        {
            if (unaVac == null) throw new Exception("La vacuna no puede ser nula");
            unaVac.Validar();
            DateTime aptoVacuna = _fechaNac.AddMonths(3);
            if (_fechaNac > aptoVacuna) throw new Exception("El animal no se puede vacunar ya que aun no tiene 3 meses");
            _vacunas.Add(unaVac);
        }
        public virtual double CalcularPrecioCrianza()
        {
            double costoCrianza = _costoAdquisicion + _costoAlimentacion + 200 * _vacunas.Count;
            return costoCrianza;
        }
        public abstract double CalculoPrecioPotencialVenta();

        public double CalculoGananciaAnimal()
        {
            double gananciaAnimal = CalculoPrecioPotencialVenta() - CalcularPrecioCrianza();
            return Math.Round(gananciaAnimal, 2);
        }
        public abstract string Tipo();

    }
}
