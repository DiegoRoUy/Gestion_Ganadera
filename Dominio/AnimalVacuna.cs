using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class AnimalVacuna : IValidable
    {
        private Vacuna _vacuna;
        private DateTime _fechaVac;
        private  DateTime _vtoVacuna;

        public AnimalVacuna(Vacuna vacuna, DateTime fechaVac)
        {
            _vacuna = vacuna;
            _fechaVac = fechaVac;
            _vtoVacuna = _fechaVac.AddYears(1);
        }
        public DateTime FechaVacunacion
        {
            get { return _fechaVac; }
        }

        public void Validar()
        {
            ValidarVacuna();
            ValidarFechaVacunacion();
        }

        private void ValidarVacuna()
        {
            if (_vacuna == null) throw new Exception("La vacuna no puede ser nula");
        }
        private void ValidarFechaVacunacion()
        {
            DateTime _fechaHoy = DateTime.Now.Date;
            if (_fechaVac.Date > _fechaHoy) throw new Exception("La fecha no puede ser posterior a hoy");
        }
        public override string ToString()
        {
            return $"Vacuna: {_vacuna.Nombre} - Fecha de vacunacion {_fechaVac.ToShortDateString()} - Fecha Vto vacuna: {_vtoVacuna.ToShortDateString()}";
        }
    }
}
