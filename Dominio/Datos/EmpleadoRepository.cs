using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

public class EmpleadoRepository : IEmpleadoRepository
{
    private ConexionSQLite conexion = new ConexionSQLite();

    public void Agregar(Empleado emp)
    {
        try
        {
            using var con = conexion.ObtenerConexion();
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = "INSERT INTO Empleado (Nombre, Departamento, Posicion, Activo) VALUES (@n,@d,@p,1)";

            cmd.Parameters.AddWithValue("@n", emp.Nombre);
            cmd.Parameters.AddWithValue("@d", emp.Departamento);
            cmd.Parameters.AddWithValue("@p", emp.Posicion);

            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al agregar empleado: " + ex.Message);
        }
    }

    public List<Empleado> ObtenerTodos()
    {
        var lista = new List<Empleado>();

        using var con = conexion.ObtenerConexion();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT * FROM Empleado";

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Empleado
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Departamento = reader.GetString(2),
                Posicion = reader.GetString(3),
                Activo = reader.GetInt32(4) == 1
            });
        }

        return lista;
    }

    public Empleado? ObtenerPorId(int id)
    {
        using var con = conexion.ObtenerConexion();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT * FROM Empleado WHERE Id=@id";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Empleado
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Departamento = reader.GetString(2),
                Posicion = reader.GetString(3),
                Activo = reader.GetInt32(4) == 1
            };
        }

        return null; // ahora permitido
    }

    public void Actualizar(Empleado emp)
    {
        try
        {
            using var con = conexion.ObtenerConexion();
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = @"UPDATE Empleado 
                                SET Nombre=@n, Departamento=@d, Posicion=@p 
                                WHERE Id=@id";

            cmd.Parameters.AddWithValue("@n", emp.Nombre);
            cmd.Parameters.AddWithValue("@d", emp.Departamento);
            cmd.Parameters.AddWithValue("@p", emp.Posicion);
            cmd.Parameters.AddWithValue("@id", emp.Id);

            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al actualizar: " + ex.Message);
        }
    }

    public void Desactivar(int id)
    {
        try
        {
            using var con = conexion.ObtenerConexion();
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = "UPDATE Empleado SET Activo=0 WHERE Id=@id";

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al desactivar: " + ex.Message);
        }
    }
}