using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

public class FichajeRepository : IFichajeRepository
{
    private ConexionSQLite conexion = new ConexionSQLite();

    public void RegistrarEntrada(int empleadoId)
    {
        try
        {
            using var con = conexion.ObtenerConexion();
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = @"INSERT INTO RegistroFichaje 
                                (EmpleadoId, FechaEntrada) 
                                VALUES (@id, @fecha)";

            cmd.Parameters.AddWithValue("@id", empleadoId);
            cmd.Parameters.AddWithValue("@fecha", DateTime.Now);

            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al registrar entrada: " + ex.Message);
        }
    }

    public void RegistrarSalida(int empleadoId)
    {
        try
        {
            using var con = conexion.ObtenerConexion();
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = @"UPDATE RegistroFichaje 
                                SET FechaSalida = @salida 
                                WHERE EmpleadoId = @id 
                                AND FechaSalida IS NULL";

            cmd.Parameters.AddWithValue("@id", empleadoId);
            cmd.Parameters.AddWithValue("@salida", DateTime.Now);

            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al registrar salida: " + ex.Message);
        }
    }

    public List<RegistroFichaje> ObtenerPorMes(int mes, int año)
    {
        var lista = new List<RegistroFichaje>();

        using var con = conexion.ObtenerConexion();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT * FROM RegistroFichaje";

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            DateTime entrada = DateTime.Parse(reader.GetString(2));

            if (entrada.Month == mes && entrada.Year == año)
            {
                lista.Add(new RegistroFichaje
                {
                    Id = reader.GetInt32(0),
                    EmpleadoId = reader.GetInt32(1),
                    FechaEntrada = entrada,
                    FechaSalida = reader.IsDBNull(3) ? null : DateTime.Parse(reader.GetString(3))
                });
            }
        }

        return lista;
    }
}