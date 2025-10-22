using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Potrero : IValidable, IComparable<Potrero>
    {
        private int _id;
        private static int s_UltID = 1;
        private string _desc;
        private int _cantHec;
        private int _capacidadMax;
        private List<Animal> _animales = new List<Animal>();

        public Potrero(string desc, int cantHec, int capacidadMax)
        {
            _id = s_UltID;
            s_UltID++;
            _desc = desc;
            _cantHec = cantHec;
            _capacidadMax = capacidadMax;
        }

        public List<Animal> Animales
        {
            get { return _animales; }
        }
        public string Descripcion
        {
            get { return _desc; }
        }
        public int Identificador

        {
            get { return _id; }
        }

        public int Hectareas
        {
            get { return _cantHec; }

        }
        public int CantidadAnimales
        {
            get { return _capacidadMax; }

        }

        public void Validar()
        {
            ValidarDescripcion();
            ValidarCantidadHectareas();
            ValidarCapacidadMaxima();
        }
        private void ValidarDescripcion()
        {
            if (string.IsNullOrEmpty(_desc)) throw new Exception("La descripcion no puede ser vacio");
        }
        private void ValidarCantidadHectareas()
        {
            if (_cantHec < 0) throw new Exception("La cantidad de hectareas tiene que ser mayor a 0");
        }
        private void ValidarCapacidadMaxima()
        {
            if (_capacidadMax < 0) throw new Exception("La capacidad maxima del potrero tiene que ser mayor a 0");

        }
        public void AgregarAnimalListaPotrero(Animal unAnimal)
        {
            if (unAnimal == null) throw new Exception("El animal no puede ser nulo");
            if (_animales.Count >= _capacidadMax) throw new Exception("El potrero ya ha llegado al límite de capacidad y no puede aceptar más animales.");
            if (unAnimal.EstaEnPotrero) throw new Exception("El animal ya tiene asignado un potrero");
            _animales.Add(unAnimal);
            unAnimal.EstaEnPotrero = true;
        }

        public override string ToString()
        {
            return $"Id Potrero: {Identificador} - Descripcion:{_desc} - Cantidad de Hectareas: {_cantHec} - Capacidad Maxima:{_capacidadMax}";

        }


        public double CalculoGananciaPorPotrero()
        {
            double gananciaPorPotrero = 0;
            foreach (Animal unAnimal in _animales)
            {
                gananciaPorPotrero += unAnimal.CalculoGananciaAnimal();
            }

            return Math.Round(gananciaPorPotrero,2);

        }

        public int CompareTo(Potrero? other)
        {
            int retorno= this._capacidadMax.CompareTo(other._capacidadMax);
            if (retorno == 0) retorno= this._animales.Count.CompareTo(other._animales.Count)*-1;
            return retorno;
        }
    }
}
