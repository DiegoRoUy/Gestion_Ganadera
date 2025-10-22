using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Capataz : Empleado, IValidable
    {

        private int _cantEmp;

        public Capataz(int cantEmp, string email, string contrasenia, string nombre, DateTime fechaIngreso) : base(email, contrasenia, nombre, fechaIngreso)
        {
            _cantEmp = cantEmp;
        }


        public override void Validar()
        {
            base.Validar();
            if (_cantEmp < 0) throw new Exception("La cantidad de empleados tiene que ser mayor a 0");
        }
        public override string ToString()
        {
            return $"Nombre: {_nombre} - Email: {_email} - Contraseña: {_contrasenia} - Cargo: Capataz - Empleados a cargo: {_cantEmp} - Fecha de ingreso: {_fechaIngreso}";
        }
        public override string Tipo()
        {
            return "Capataz";
        }
    }
}
