using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Vacuna : IValidable
    {
     
        private string _nombre;
        private string _desc;
        private string _patogeno;

        public Vacuna(string nombre, string desc, string patogeno)
        {
           
            _nombre = nombre;
            _desc = desc;
            _patogeno = patogeno;
        }

        public string Nombre
        {
            get { return _nombre; }
        }
        public string Descripcion
        {
            get { return _desc; }
        }
        public string Patogeno
        {
            get { return _patogeno; }
        }

        public void Validar()
        {
            ValidarNombre();
            ValidarDescripcion();
            ValidarPatogeno();
        }
        private void ValidarNombre()
        {
            if (string.IsNullOrEmpty(_nombre)) throw new Exception("El nombre no puede ser vacio");
        }
        private void ValidarDescripcion()
        {
            if (string.IsNullOrEmpty(_desc)) throw new Exception("La descripcion no puede ser vacia");
        }
        private void ValidarPatogeno()
        {
            if (string.IsNullOrEmpty(_patogeno)) throw new Exception("El patogeno no puede ser vacia");
        }

        public override bool Equals(object obj)
        {
            Vacuna vac = obj as Vacuna;
            return vac != null && vac._nombre.Equals(this._nombre);
        }

        public override string ToString()
        {
            return $"Nombre: {_nombre} - Descripcion: {_desc} - Patogeno: {_patogeno}";
        }
    }
}
