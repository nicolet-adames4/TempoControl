using Microsoft.Data.Sqlite;

public class ConexionSQLite
{
    private string connectionString = "Data Source=tempo.db";

    public SqliteConnection ObtenerConexion()
    {
        return new SqliteConnection(connectionString);
    }

    public void CrearTablas()
    {
        using var con = ObtenerConexion();
        con.Open();

        var cmd = con.CreateCommand();

        cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS Empleado(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Nombre TEXT,
            Departamento TEXT,
            Posicion TEXT,
            Activo INTEGER
        );

        CREATE TABLE IF NOT EXISTS RegistroFichaje(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            EmpleadoId INTEGER,
            FechaEntrada TEXT,
            FechaSalida TEXT
        );";

        cmd.ExecuteNonQuery();
    }
}