using System;
using System.Collections.Generic;
using System.Text;

namespace Gestordeprestamo
{
    public class Laboratorio
    {
        private int idLaboratorio;
        private string clave;
        private string nombre;
        private string descripcion;
        private string estado;

        public Laboratorio(int idLaboratorio, string clave, string nombre, string descripcion, string estado)
        {
            this.idLaboratorio = idLaboratorio;
            this.clave = clave;
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.estado = estado;
        }

        public int IdLaboratorio { get => idLaboratorio; set => idLaboratorio = value; }
        public string Clave { get => clave; set => clave = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public string Estado { get => estado; set => estado = value; }

        public override string ToString()
        {
            return Clave + " - " + Nombre;
        }
    }
}
