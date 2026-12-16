using System.Data;

namespace Gestordeprestamo;

internal static class CatalogoRepository
{
    internal static readonly Dictionary<string, string[]> Campos = new()
    {
        ["materiales"] = ["clave", "Nombre", "categoria", "Descripcion", "CostoDevolucion", "estado"],
        ["laboratorios"] = ["clave", "Nombre", "Descripcion", "ubicacion", "capacidad", "encargado", "estado"],
        ["laboratorista"] = ["numEmpleado", "Nombre", "Correo", "Turno", "idLaboratorio", "estado"],
        ["alumno"] = ["Matricula", "Nombre", "Carrera", "Grupo", "correo", "estado"]
    };
    internal static string Id(string tabla) => tabla switch
    {
        "materiales" => "idMateriales", "laboratorios" => "IdLaboratorio",
        "laboratorista" => "idLaboratorista", "alumno" => "idAlumno",
        _ => throw new ArgumentException("Catálogo inválido.")
    };
    internal static DataTable Listar(string tabla)
    {
        var campos = Campos[tabla];
        string extra = tabla == "materiales" ? ", (SELECT COUNT(*) FROM ejemplares e WHERE e.idMateriales=t.idMateriales AND e.Status=1) AS Existencia" : "";
        return MySQLConnection.Consultar($"SELECT {Id(tabla)}, {string.Join(",", campos.Select(x => "t.`" + x + "`"))}{extra} FROM `{tabla}` t ORDER BY {Id(tabla)}");
    }
    internal static long Guardar(string tabla, int? id, object?[] valores, byte[]? imagen = null, bool cambiarImagen = false, string? usuarioLogin = null, string? passwordLogin = null, string? alumnoPassword = null, string? laboratoristaPassword = null)
    {
        var esAdmin = string.Equals(SesionActual.Rol, "Administrador", StringComparison.OrdinalIgnoreCase);
        if (!esAdmin)
        {
            if (tabla != "materiales") throw new InvalidOperationException("Solo el administrador puede modificar catálogos.");
            if (!id.HasValue) throw new InvalidOperationException("Solo el administrador puede registrar materiales.");
            if (Convert.ToString(valores.Last()) == "Inactivo") throw new InvalidOperationException("Solo el administrador puede dar de baja materiales.");
        }
        var campos = Campos[tabla];
        if (valores.Length != campos.Length) throw new ArgumentException("Datos incompletos.");
        foreach (var i in new[] { 0, 1 })
            if (string.IsNullOrWhiteSpace(Convert.ToString(valores[i]))) throw new InvalidOperationException("Identificador y nombre son obligatorios.");
        if (tabla == "materiales" && Convert.ToDecimal(valores[4]) < 0) throw new InvalidOperationException("El costo no puede ser negativo.");
        if (tabla == "alumno" && (string.IsNullOrWhiteSpace(Convert.ToString(valores[2])) || string.IsNullOrWhiteSpace(Convert.ToString(valores[3]))))
            throw new InvalidOperationException("Carrera y grupo son obligatorios.");
        if (tabla == "laboratorista" && valores[4] == null) throw new InvalidOperationException("Seleccione un laboratorio.");
        using var c = MySQLConnection.Abrir();
        using var tx = c.BeginTransaction();
        if (id.HasValue)
        {
            MySQLConnection.Consultar(c, tx, $"SELECT {Id(tabla)} FROM `{tabla}` WHERE {Id(tabla)}=@p0 FOR UPDATE", id);
            if (Convert.ToString(valores[^1]) == "Inactivo") ValidarBaja(c, tx, tabla, id.Value);
        }
        if (tabla == "laboratorista")
        {
            var lab = MySQLConnection.Consultar(c, tx, "SELECT estado FROM laboratorios WHERE IdLaboratorio=@p0 FOR UPDATE", valores[4]);
            if (lab.Rows.Count == 0 || Convert.ToString(lab.Rows[0][0]) != "Activo") throw new InvalidOperationException("El laboratorio debe estar activo.");
        }
        var lista = valores.ToList();
        string sql;
        long nuevoId;
        if (id.HasValue)
        {
            sql = $"UPDATE `{tabla}` SET " + string.Join(",", campos.Select((f, i) => $"`{f}`=@p{i}"));
            if (tabla == "materiales" && cambiarImagen) { sql += $",fotografia=@p{lista.Count}"; lista.Add(imagen); }
            sql += $" WHERE {Id(tabla)}=@p{lista.Count}"; lista.Add(id);
            MySQLConnection.Ejecutar(c, tx, sql, lista.ToArray());
            nuevoId = id.Value;
        }
        else
        {
            var columnas = campos.ToList();
            if (tabla == "materiales") { columnas.Add("fotografia"); lista.Add(imagen); }
            sql = $"INSERT INTO `{tabla}` ({string.Join(",", columnas.Select(f => "`" + f + "`"))}) VALUES ({string.Join(",", lista.Select((_, i) => "@p" + i))})";
            nuevoId = MySQLConnection.Ejecutar(c, tx, sql, lista.ToArray());
        }
        if (esAdmin)
        {
            if (tabla == "alumno")
            {
                var matricula = Convert.ToString(valores[0])?.Trim() ?? "";
                if (id.HasValue)
                {
                    var alumRow = MySQLConnection.Consultar(c, tx, "SELECT idUsuario FROM alumno WHERE idAlumno=@p0", id.Value);
                    object? idUsrObj = alumRow.Rows.Count > 0 ? alumRow.Rows[0][0] : null;
                    if (idUsrObj == null || idUsrObj == DBNull.Value)
                    {
                        if (!string.IsNullOrWhiteSpace(alumnoPassword))
                        {
                            var exists = MySQLConnection.Consultar(c, tx, "SELECT idUsuario FROM usuario WHERE Nombre=@p0", matricula);
                            if (exists.Rows.Count > 0) throw new InvalidOperationException("Ya existe un usuario con esa matrícula.");
                            long idUsr = MySQLConnection.Ejecutar(c, tx, "INSERT INTO usuario(Nombre,`Contraseña`,Rol,estado) VALUES(@p0,@p1,'Alumno','Activo')", matricula, alumnoPassword);
                            MySQLConnection.Ejecutar(c, tx, "UPDATE alumno SET idUsuario=@p0 WHERE idAlumno=@p1", idUsr, id.Value);
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(alumnoPassword))
                            MySQLConnection.Ejecutar(c, tx, "UPDATE usuario SET `Contraseña`=@p0 WHERE idUsuario=@p1", alumnoPassword, Convert.ToInt32(idUsrObj));
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(alumnoPassword)) throw new InvalidOperationException("La contraseña del alumno es obligatoria.");
                    var exists = MySQLConnection.Consultar(c, tx, "SELECT idUsuario FROM usuario WHERE Nombre=@p0", matricula);
                    if (exists.Rows.Count > 0) throw new InvalidOperationException("Ya existe un usuario con esa matrícula.");
                    long idUsr = MySQLConnection.Ejecutar(c, tx, "INSERT INTO usuario(Nombre,`Contraseña`,Rol,estado) VALUES(@p0,@p1,'Alumno','Activo')", matricula, alumnoPassword);
                    MySQLConnection.Ejecutar(c, tx, "UPDATE alumno SET idUsuario=@p0 WHERE idAlumno=@p1", idUsr, nuevoId);
                }
            }
            else if (tabla == "laboratorista")
            {
                var numEmp = Convert.ToString(valores[0])?.Trim() ?? "";
                if (id.HasValue)
                {
                    var labRow = MySQLConnection.Consultar(c, tx, "SELECT idUsuario FROM laboratorista WHERE idLaboratorista=@p0", id.Value);
                    object? idUsrObj = labRow.Rows.Count > 0 ? labRow.Rows[0][0] : null;
                    if (idUsrObj == null || idUsrObj == DBNull.Value)
                    {
                        if (!string.IsNullOrWhiteSpace(laboratoristaPassword))
                        {
                            var exists = MySQLConnection.Consultar(c, tx, "SELECT idUsuario FROM usuario WHERE Nombre=@p0", numEmp);
                            if (exists.Rows.Count > 0) throw new InvalidOperationException("Ya existe un usuario con ese número de empleado.");
                            long idUsr = MySQLConnection.Ejecutar(c, tx, "INSERT INTO usuario(Nombre,`Contraseña`,Rol,estado) VALUES(@p0,@p1,'Laboratorista','Activo')", numEmp, laboratoristaPassword);
                            MySQLConnection.Ejecutar(c, tx, "UPDATE laboratorista SET idUsuario=@p0 WHERE idLaboratorista=@p1", idUsr, id.Value);
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(laboratoristaPassword))
                            MySQLConnection.Ejecutar(c, tx, "UPDATE usuario SET `Contraseña`=@p0 WHERE idUsuario=@p1", laboratoristaPassword, Convert.ToInt32(idUsrObj));
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(laboratoristaPassword)) throw new InvalidOperationException("La contraseña del laboratorista es obligatoria.");
                    var exists = MySQLConnection.Consultar(c, tx, "SELECT idUsuario FROM usuario WHERE Nombre=@p0", numEmp);
                    if (exists.Rows.Count > 0) throw new InvalidOperationException("Ya existe un usuario con ese número de empleado.");
                    long idUsr = MySQLConnection.Ejecutar(c, tx, "INSERT INTO usuario(Nombre,`Contraseña`,Rol,estado) VALUES(@p0,@p1,'Laboratorista','Activo')", numEmp, laboratoristaPassword);
                    MySQLConnection.Ejecutar(c, tx, "UPDATE laboratorista SET idUsuario=@p0 WHERE idLaboratorista=@p1", idUsr, nuevoId);
                }
            }
        }
        tx.Commit();
        return nuevoId;
    }
    private static void ValidarBaja(MySql.Data.MySqlClient.MySqlConnection c, MySql.Data.MySqlClient.MySqlTransaction tx, string tabla, int id)
    {
        string? sql = tabla switch
        {
            "materiales" => "SELECT idEjemplar FROM ejemplares WHERE idMateriales=@p0 AND Prestado=1",
            "laboratorios" => "SELECT idEjemplar FROM ejemplares WHERE idLaboratorio=@p0 UNION ALL SELECT idLaboratorista FROM laboratorista WHERE idLaboratorio=@p0 AND estado='Activo'",
            "alumno" => "SELECT idPrestamo FROM prestamos WHERE idAlumno=@p0 AND Status<>'DEVUELTO'",
            "laboratorista" => "SELECT idPrestamo FROM prestamos WHERE idLaboratorista=@p0 AND Status<>'DEVUELTO'",
            _ => null
        };
        if (sql != null && MySQLConnection.Consultar(c, tx, sql, id).Rows.Count > 0)
            throw new InvalidOperationException("No se puede dar de baja: existen asociaciones o préstamos sin concluir.");
    }
}
