using System;
using System.Collections.Generic;

namespace Gestordeprestamo
{
    public class MaterialPrestamo
    {
        public string Clave { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Laboratorio { get; set; } = string.Empty;
        public decimal CostoDevolucion { get; set; }

        public override string ToString()
        {
            return $"{Clave} - {Descripcion} [{Laboratorio}]";
        }
    }

    public class EjemplarPrestamo
    {
        public string Id { get; set; } = string.Empty;
        public string ClaveMaterial { get; set; } = string.Empty;
        public string Laboratorio { get; set; } = string.Empty;
        public bool Disponible { get; set; } = true;

        public override string ToString()
        {
            return Id;
        }
    }

    public class EjemplarEnPrestamo
    {
        public string EjemplarId { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public string MaterialDescripcion { get; set; } = string.Empty;
        public string Laboratorio { get; set; } = string.Empty;
        public decimal CostoDevolucion { get; set; }
    }

    public class Prestamo
    {
        public string Folio { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public string NombreAlumno { get; set; } = string.Empty;
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public string Observaciones { get; set; } = string.Empty;
        public string Estatus { get; set; } = "ACTIVO";
        public List<EjemplarEnPrestamo> Ejemplares { get; set; } = new List<EjemplarEnPrestamo>();
        public List<string> EjemplaresDevueltos { get; set; } = new List<string>();
    }
}
