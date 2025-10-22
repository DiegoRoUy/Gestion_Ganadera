
    using Dominio.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace Dominio
    {
        public class Peon : Empleado, IValidable
        {


            private bool _residente;
            private List<Tarea> _tarea = new List<Tarea>();

            public Peon(string email, string contrasenia, string nombre, DateTime fechaIngreso, bool residente) : base(email, contrasenia, nombre, fechaIngreso)
            {
                _residente = residente;
            }
            public Peon() { }
            public bool Residente
            {
                get { return _residente; }
                set { _residente = value; }

            }
            public List<Tarea> Tareas
            {
                get { return _tarea; }
                set { _tarea = value; }
            }

            public void Validar()
            {
                base.Validar();
            }

            public void AgregarTarea(Tarea tarea)
            {
                if (tarea == null) throw new Exception("La tarea no puede ser nula");
                tarea.Validar();
                _tarea.Add(tarea);
            }
            public override string ToString()
            {
                string retorno = $"Nombre: {_nombre} - Email: {_email} - Contraseña: {_contrasenia} - Cargo: Peon - Residente: {Residente} - Fecha de ingreso: {_fechaIngreso}";
                if (_tarea.Count > 0)
                {
                    foreach (Tarea unaTa in _tarea)
                    {
                        retorno += $"\n --> {unaTa}";
                    }
                }
                else
                {
                    retorno += "\n -> Este empleado aun no tiene tareas";
                }

                return retorno;
            }

            public List<Tarea> ListaTareasPendientes()
            {
                List<Tarea> listado = new List<Tarea>();
                foreach (Tarea tarea in Tareas)
                {
                    if (!tarea.TareaCulminada)
                    {
                        listado.Add(tarea);
                    }
                }
                return listado;
            }   
           public Tarea BuscarTarea( int id)
            {
                foreach(Tarea t in _tarea)
                {
                    if(t.Id== id) return t;
                }
                return null;
            }
            public void FinTarea(int id, string comentario, DateTime fechaFin)
            {
                Tarea t = BuscarTarea(id);
                t.Validar();
                if (t == null) throw new Exception("No se encontro la tarea");
                t.FinTarea(fechaFin, comentario);
            }

            public override string Tipo()
            {
                return "Peon";
            }


        }
    }
