using System;
using System.Collections.Generic;
using System.Text;

namespace Gestordeprestamo
{
    public class Usuario
    {
        private int idUsuario;
        private string nombre;
        private string contraseña;
        private string rol;

        public Usuario(int idUsuario, string nombre, string contraseña, string rol)
        {
            this.idUsuario = idUsuario;
            this.nombre = nombre;
            this.contraseña = contraseña;
            this.rol = rol;
        }

        public int IdUsuario { get => idUsuario; set => idUsuario = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Contraseña { get => contraseña; set => contraseña = value; }
        public string Rol { get => rol; set => rol = value; }

        public override string ToString()
        {
            return Nombre + " - " + Nomb;
        }
    }
}
