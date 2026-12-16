using System.Collections;
using System.Data;
using MySql.Data.MySqlClient;

namespace Gestordeprestamo;

// Punto único de conexión. SCIP_MYSQL permite cambiar servidor/credenciales sin recompilar.
public class MySQLConnection : IDisposable
{
    public static string Cadena => Environment.GetEnvironmentVariable("SCIP_MYSQL")
        ?? "Server=127.0.0.1;Port=3306;Database=scipdb;User ID=root;Password=;SslMode=Disabled;Connection Timeout=5;";
    private MySqlConnection? conexion;
    public static MySqlConnection Abrir()
    {
        var c = new MySqlConnection(Cadena);
        try { c.Open(); return c; }
        catch { c.Dispose(); throw; }
    }
    public static MySqlCommand Comando(MySqlConnection c, MySqlTransaction? tx, string sql, params object?[] valores)
    {
        var cmd = new MySqlCommand(sql, c, tx);
        for (int i = 0; i < valores.Length; i++) cmd.Parameters.AddWithValue("@p" + i, valores[i] ?? DBNull.Value);
        return cmd;
    }
    public static DataTable Consultar(string sql, params object?[] valores)
    {
        using var c = Abrir();
        return Consultar(c, null, sql, valores);
    }
    public static DataTable Consultar(MySqlConnection c, MySqlTransaction? tx, string sql, params object?[] valores)
    {
        using var cmd = Comando(c, tx, sql, valores);
        using var ad = new MySqlDataAdapter(cmd);
        var tabla = new DataTable();
        ad.Fill(tabla);
        return tabla;
    }
    public static long Ejecutar(MySqlConnection c, MySqlTransaction? tx, string sql, params object?[] valores)
    {
        using var cmd = Comando(c, tx, sql, valores);
        cmd.ExecuteNonQuery();
        return cmd.LastInsertedId;
    }
    public static void Ejecutar(string sql, params object?[] valores)
    {
        using var c = Abrir();
        Ejecutar(c, null, sql, valores);
    }
    public bool conectar() => conectar(Cadena);
    public bool conectar(string cadena)
    {
        cerrarConexion();
        conexion = new MySqlConnection(cadena);
        conexion.Open();
        return true;
    }
    public void cerrarConexion() { conexion?.Dispose(); conexion = null; }
    public DataSet obtenerDatos(string sql)
    {
        if (conexion == null) conectar();
        var ds = new DataSet();
        var tabla = Consultar(conexion!, null, sql);
        tabla.TableName = "Resultado";
        ds.Tables.Add(tabla);
        return ds;
    }
    public bool ejecutarTransaccion(ArrayList sentencias)
    {
        if (conexion == null) conectar();
        using var tx = conexion!.BeginTransaction();
        foreach (string sql in sentencias) Ejecutar(conexion, tx, sql);
        tx.Commit();
        return true;
    }
    public void Dispose() => cerrarConexion();
}
