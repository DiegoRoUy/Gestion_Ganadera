using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public abstract class Empleado : IValidable
    {
        protected string _email;
        protected string _contrasenia;
        protected string _nombre;
        protected DateTime _fechaIngreso;


        public Empleado(string email, string contrasenia, string nombre, DateTime fechaIngreso)
        {
            _email = email;
            _contrasenia = contrasenia;
            _nombre = nombre;
            _fechaIngreso = fechaIngreso;

        }
        public Empleado() { }
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }

        }
        public DateTime FechaDeIngreso
        {
            get { return _fechaIngreso; }
            set { _fechaIngreso = value; }

        }
        public string Contrasenia
        {
            get { return _contrasenia; }
            set { _contrasenia = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }

        }
        public virtual void Validar()
        {
            ValidarEmails();        
            ValidarContrasenia();
            ValidarNombre();
            ValidarFechaIngreso();
        }  
        public void ValidarEmails()
        {
            //verifica que no sea vacio, que tenga un solo @ y que tenga un .com
            bool invalido = false;
            int contador = 0;
            bool tieneCom = false;
            if (string.IsNullOrEmpty(_email)) invalido = true;         
            if (!invalido)
            {
                foreach (char c in _email)
                {
                    if (c == '@')
                    {
                        contador++;
                    }
                }
                for (int i = 0; i < _email.Length - 3; i++)
                {
                    string parte = _email.Substring(i, 4);
                    if (parte == ".com")
                    {
                        tieneCom = true;
                        break;
                    }
                }
            }
            if (invalido || contador != 1 || !tieneCom) throw new Exception("El email no es valido");         
        }
        private void ValidarContrasenia()
        {
            if (string.IsNullOrEmpty(_contrasenia) || _contrasenia.Length < 8) throw new Exception("La contraseña tiene que tener minimo 8 caracteres y no puede ser nulo");
        }
        private void ValidarNombre()
        {
            if (string.IsNullOrEmpty(_nombre)) throw new Exception("El nombre no puede ser nulo");
        }
        private void ValidarFechaIngreso()
        {
            if (_fechaIngreso.Equals(DateTime.MinValue)) throw new Exception("La fecha no puede estar vacia");
            DateTime _fechaHoy = DateTime.Now.Date;
            if (_fechaIngreso.Date > _fechaHoy) throw new Exception("La fecha no puede ser posterior a hoy");

        }
        public override bool Equals(object obj) 
        {
            Empleado email = obj as Empleado;
            return email != null && email._email.Equals(this._email);
            
        }
        public override string ToString()
        {
            return $"Nombre: {_nombre} - Email: {_email} - Contraseña: {_contrasenia}  - Fecha de ingreso: {_fechaIngreso}";
        }
        public abstract string Tipo();

    }

}
