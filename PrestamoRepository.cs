using System.Data;

namespace Gestordeprestamo;

internal static class PrestamoRepository
{
    public static IReadOnlyList<MaterialPrestamo> Materiales()
    {
        var t = MySQLConnection.Consultar(@"SELECT m.idMateriales,m.clave,m.Nombre,m.CostoDevolucion,COALESCE(GROUP_CONCAT(DISTINCT l.Nombre ORDER BY l.Nombre SEPARATOR ', '),'') AS Labs
            FROM materiales m LEFT JOIN ejemplares e ON e.idMateriales=m.idMateriales AND e.Status=1 LEFT JOIN laboratorios l ON l.IdLaboratorio=e.idLaboratorio
            WHERE m.estado='Activo' GROUP BY m.idMateriales ORDER BY m.Nombre");
        return t.AsEnumerable().Select(r => new MaterialPrestamo
        {
            IdMaterial = Convert.ToInt32(r[0]), Clave = Convert.ToString(r[1]) ?? "",
            Descripcion = Convert.ToString(r[2]) ?? "", CostoDevolucion = Convert.ToDecimal(r[3]),
            Laboratorio = Convert.ToString(r[4]) ?? ""
        }).ToList();
    }

    public static IReadOnlyList<EjemplarPrestamo> EjemplaresDisponibles(int idMaterial)
    {
        var t = MySQLConnection.Consultar("SELECT e.idEjemplar,e.numEjemplar FROM ejemplares e WHERE e.idMateriales=@p0 AND e.Status=1 AND e.Prestado=0 ORDER BY e.numEjemplar", idMaterial);
        return t.AsEnumerable().Select(r => new EjemplarPrestamo { IdEjemplar = Convert.ToInt32(r[0]), NumEjemplar = Convert.ToString(r[1]) ?? "" }).ToList();
    }

    public static (int IdAlumno, string Nombre)? BuscarAlumno(string matricula)
    {
        var t = MySQLConnection.Consultar("SELECT idAlumno,Nombre FROM alumno WHERE Matricula=@p0 AND estado='Activo'", matricula.Trim());
        if (t.Rows.Count == 0) return null;
        return (Convert.ToInt32(t.Rows[0][0]), Convert.ToString(t.Rows[0][1]) ?? "");
    }

    public static void RegistrarPrestamo(Prestamo p, int idLaboratorista)
    {
        if (p.Ejemplares.Count == 0) throw new InvalidOperationException("Agregue al menos un ejemplar.");
        var alumno = BuscarAlumno(p.Matricula);
        if (alumno == null) throw new InvalidOperationException("Matrícula no encontrada o inactiva.");
        using var c = MySQLConnection.Abrir();
        using var tx = c.BeginTransaction();
        var ej0 = MySQLConnection.Consultar(c, tx, "SELECT idLaboratorio,Prestado FROM ejemplares WHERE idEjemplar=@p0 FOR UPDATE", p.Ejemplares[0].IdEjemplar);
        if (ej0.Rows.Count == 0) throw new InvalidOperationException("Ejemplar no existe.");
        if (Convert.ToInt32(ej0.Rows[0][1]) == 1) throw new InvalidOperationException("Ejemplar ya prestado.");
        int idLab = Convert.ToInt32(ej0.Rows[0][0]);
        long idPrestamo = MySQLConnection.Ejecutar(c, tx,
            "INSERT INTO prestamos(idAlumno,idLaboratorista,idLaboratorio,Status,Observaciones,fechaPrestamo,fechaDevolucion) VALUES(@p0,@p1,@p2,'ACTIVO',@p3,@p4,@p5)",
            alumno.Value.IdAlumno, idLaboratorista, idLab, p.Observaciones, p.FechaPrestamo.Date, p.FechaDevolucion.Date);
        foreach (var e in p.Ejemplares)
        {
            var ej = MySQLConnection.Consultar(c, tx, "SELECT idLaboratorio,Prestado FROM ejemplares WHERE idEjemplar=@p0 FOR UPDATE", e.IdEjemplar);
            if (ej.Rows.Count == 0) throw new InvalidOperationException("Ejemplar no existe.");
            if (Convert.ToInt32(ej.Rows[0][0]) != idLab) throw new InvalidOperationException("Todos los ejemplares deben ser del mismo laboratorio.");
            if (Convert.ToInt32(ej.Rows[0][1]) == 1) throw new InvalidOperationException($"Ejemplar {e.NumEjemplar} no disponible.");
            MySQLConnection.Ejecutar(c, tx, "INSERT INTO detalleprestamo(idPrestamo,idEjemplar,Observaciones,condicion,costo) VALUES(@p0,@p1,'','Prestado',0)", idPrestamo, e.IdEjemplar);
            MySQLConnection.Ejecutar(c, tx, "UPDATE ejemplares SET Prestado=1 WHERE idEjemplar=@p0", e.IdEjemplar);
        }
        tx.Commit();
        p.IdPrestamo = (int)idPrestamo;
        p.NombreAlumno = alumno.Value.Nombre;
    }

    public static Prestamo? BuscarPrestamo(int idPrestamo)
    {
        var p = MySQLConnection.Consultar(@"SELECT p.idPrestamo,a.Matricula,a.Nombre,p.fechaPrestamo,p.fechaDevolucion,p.Observaciones,p.Status
            FROM prestamos p JOIN alumno a ON a.idAlumno=p.idAlumno WHERE p.idPrestamo=@p0", idPrestamo);
        if (p.Rows.Count == 0) return null;
        var r = p.Rows[0];
        var prestamo = new Prestamo
        {
            IdPrestamo = Convert.ToInt32(r[0]), Matricula = Convert.ToString(r[1]) ?? "", NombreAlumno = Convert.ToString(r[2]) ?? "",
            FechaPrestamo = Convert.ToDateTime(r[3]).Date, FechaDevolucion = Convert.ToDateTime(r[4]).Date,
            Observaciones = Convert.ToString(r[5]) ?? "", Estatus = Convert.ToString(r[6]) ?? "ACTIVO"
        };
        var items = MySQLConnection.Consultar(@"SELECT dp.idEjemplar,e.numEjemplar,m.clave,m.Nombre,m.CostoDevolucion,l.Nombre,
            EXISTS(SELECT 1 FROM detalledevolucion dd WHERE dd.idPrestamo=@p0 AND dd.idEjemplar=dp.idEjemplar) AS devuelto
            FROM detalleprestamo dp
            JOIN ejemplares e ON e.idEjemplar=dp.idEjemplar
            JOIN materiales m ON m.idMateriales=e.idMateriales
            JOIN prestamos p2 ON p2.idPrestamo=dp.idPrestamo
            JOIN laboratorios l ON l.IdLaboratorio=p2.idLaboratorio
            WHERE dp.idPrestamo=@p0", idPrestamo);
        foreach (DataRow dr in items.Rows)
        {
            prestamo.Ejemplares.Add(new EjemplarEnPrestamo
            {
                IdEjemplar = Convert.ToInt32(dr[0]), NumEjemplar = Convert.ToString(dr[1]) ?? "",
                Clave = Convert.ToString(dr[2]) ?? "", MaterialDescripcion = Convert.ToString(dr[3]) ?? "",
                Laboratorio = Convert.ToString(dr[5]) ?? "", CostoDevolucion = Convert.ToDecimal(dr[4])
            });
            if (Convert.ToInt32(dr[6]) == 1) prestamo.EjemplaresDevueltos.Add(Convert.ToInt32(dr[0]));
        }
        return prestamo;
    }

    public static List<Prestamo> PrestamosDeAlumno(string matricula)
    {
        var list = new List<Prestamo>();
        var t = MySQLConnection.Consultar(@"SELECT p.idPrestamo FROM prestamos p JOIN alumno a ON a.idAlumno=p.idAlumno
            WHERE a.Matricula=@p0 AND p.Status<>'DEVUELTO' ORDER BY p.idPrestamo DESC", matricula);
        foreach (DataRow r in t.Rows)
        {
            var pr = BuscarPrestamo(Convert.ToInt32(r[0]));
            if (pr != null) list.Add(pr);
        }
        return list;
    }

    public static void RegistrarDevolucion(int idPrestamo, List<int> entregados, string estatusFinal, string obs, decimal danoCosto, bool danoCubierto, decimal extravioCosto, bool extravioCubierto)
    {
        var prestamo = BuscarPrestamo(idPrestamo) ?? throw new InvalidOperationException("Préstamo no encontrado.");
        using var c = MySQLConnection.Abrir();
        using var tx = c.BeginTransaction();
        var info = MySQLConnection.Consultar(c, tx, "SELECT idLaboratorista FROM prestamos WHERE idPrestamo=@p0 FOR UPDATE", idPrestamo);
        if (info.Rows.Count == 0) throw new InvalidOperationException("Préstamo no encontrado.");
        int idLab = Convert.ToInt32(info.Rows[0][0]);
        long idDev = MySQLConnection.Ejecutar(c, tx, "INSERT INTO devoluciones(idPrestamo,idLaboratorista,fecha,observaciones) VALUES(@p0,@p1,NOW(),@p2)", idPrestamo, idLab, obs);
        foreach (var idE in entregados)
        {
            if (prestamo.EjemplaresDevueltos.Contains(idE)) continue;
            MySQLConnection.Ejecutar(c, tx, "INSERT INTO detalledevolucion(idDevolucion,idPrestamo,idEjemplar,condicion) VALUES(@p0,@p1,@p2,@p3)", idDev, idPrestamo, idE, "Buen estado");
            MySQLConnection.Ejecutar(c, tx, "UPDATE detalleprestamo SET condicion=@p0 WHERE idPrestamo=@p1 AND idEjemplar=@p2", "Buen estado", idPrestamo, idE);
            MySQLConnection.Ejecutar(c, tx, "UPDATE ejemplares SET Prestado=0 WHERE idEjemplar=@p0", idE);
        }
        decimal total = (danoCosto > 0 && !danoCubierto ? danoCosto : 0) + (extravioCosto > 0 && !extravioCubierto ? extravioCosto : 0);
        if (total > 0)
            MySQLConnection.Ejecutar(c, tx, "INSERT INTO coberturas(idPrestamo,idLaboratorista,monto,observaciones) VALUES(@p0,@p1,@p2,@p3) ON DUPLICATE KEY UPDATE monto=@p2,observaciones=@p3", idPrestamo, idLab, total, obs);
        bool todos = prestamo.Ejemplares.All(e => prestamo.EjemplaresDevueltos.Contains(e.IdEjemplar) || entregados.Contains(e.IdEjemplar));
        if (todos)
            MySQLConnection.Ejecutar(c, tx, "UPDATE prestamos SET Status='DEVUELTO',fechaDevolucionReal=NOW() WHERE idPrestamo=@p0", idPrestamo);
        else
            MySQLConnection.Ejecutar(c, tx, "UPDATE prestamos SET Status='PENDIENTE_ENTREGA' WHERE idPrestamo=@p0", idPrestamo);
        tx.Commit();
    }
}
