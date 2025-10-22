using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Tarea : IValidable, IComparable<Tarea>
    {
        private int _id;
        private static int s_ultID = 1;
        private string _descripcion;
        private DateTime _fechaTarea;
        private bool _tareaCulminada;
        private DateTime _fechaFinTarea;
        private string _comentario;

        public Tarea(string descripcion, DateTime fechaTarea, bool tareaCulminada, DateTime fechaFinTarea, string comentario)
        {
            _id = s_ultID;
            s_ultID++;
            _descripcion = descripcion;
            _fechaTarea = fechaTarea;
            _tareaCulminada = tareaCulminada;
            _fechaFinTarea = fechaFinTarea;
            _comentario = comentario;
        }

        public int Id
        {
            get { return _id; }
        }
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }
        public DateTime FechaTarea
        {
            get { return _fechaTarea; }
            set { _fechaTarea = value; }
        }
        public bool TareaCulminada
        {
            get { return _tareaCulminada; }
            set { _tareaCulminada = value; }
        }
        public string ComentarioTarea
        {
            get { return _comentario; }
            set { _comentario = value; }
        }
        public DateTime FechaFinTarea
        {
            get { return _fechaFinTarea; }
            set { _fechaFinTarea = value; }
        }

        public void Validar()
        {
            ValidarDescripcion();
            ValidarInicioFechaTarea();

        }

        private void ValidarDescripcion()
        {
            if (string.IsNullOrEmpty(_descripcion)) throw new Exception("La descripcion no puede ser vacio");
        }
        private void ValidarInicioFechaTarea()
        {
            if (_fechaTarea == null || _fechaTarea == DateTime.MinValue) throw new Exception("La fecha no puede estar vacía");

        }


        public string MostrarEstado()
        {
            return _tareaCulminada ? "Completa" : "Pendiente";
        }

        public override string ToString()
        {
            return $"Identificador {_id} - Descripcion {_descripcion} - Estado: {MostrarEstado()}";
        }
        public void FinTarea(DateTime finTarea, string comentario)
        {
            
            if (_tareaCulminada) throw new Exception("La tarea ya fue completada");
            if (string.IsNullOrEmpty(comentario)) throw new Exception("El comentario no puede ser vacio");
            if (_fechaTarea > finTarea) throw new Exception("La fecha fin de tarea no puede ser anterior a la de inicio");
            _tareaCulminada = true;
            _fechaFinTarea = finTarea;
            _comentario = comentario;
        }
        public int CompareTo(Tarea? other)
        {
            return this._fechaTarea.CompareTo(other._fechaTarea);

        }
    }
}
