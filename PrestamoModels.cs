namespace Gestordeprestamo;

public class MaterialPrestamo
{
    public int IdMaterial { get; set; }
    public string Clave { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Laboratorio { get; set; } = string.Empty;
    public decimal CostoDevolucion { get; set; }
    public override string ToString() => $"{Clave} - {Descripcion} [{Laboratorio}]";
}

public class EjemplarPrestamo
{
    public int IdEjemplar { get; set; }
    public string NumEjemplar { get; set; } = string.Empty;
    public override string ToString() => NumEjemplar;
}

public class EjemplarEnPrestamo
{
    public int IdEjemplar { get; set; }
    public string NumEjemplar { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public string MaterialDescripcion { get; set; } = string.Empty;
    public string Laboratorio { get; set; } = string.Empty;
    public decimal CostoDevolucion { get; set; }
}

public class Prestamo
{
    public int IdPrestamo { get; set; }
    public string Folio => IdPrestamo.ToString();
    public string Matricula { get; set; } = string.Empty;
    public string NombreAlumno { get; set; } = string.Empty;
    public DateTime FechaPrestamo { get; set; }
    public DateTime FechaDevolucion { get; set; }
    public string Observaciones { get; set; } = string.Empty;
    public string Estatus { get; set; } = "ACTIVO";
    public List<EjemplarEnPrestamo> Ejemplares { get; set; } = new();
    public List<int> EjemplaresDevueltos { get; set; } = new();
}
