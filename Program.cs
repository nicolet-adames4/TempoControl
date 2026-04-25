using System;

class Program
{
    static void Main()
    {
        var db = new ConexionSQLite();
        db.CrearTablas();

        IEmpleadoRepository empRepo = new EmpleadoRepository();
        IFichajeRepository fichRepo = new FichajeRepository();
        var service = new FichajeService(fichRepo);

        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Agregar empleado");
            Console.WriteLine("2. Listar empleados");
            Console.WriteLine("3. Actualizar empleado");
            Console.WriteLine("4. Desactivar empleado");
            Console.WriteLine("5. Registrar entrada");
            Console.WriteLine("6. Registrar salida");
            Console.WriteLine("7. Reporte mensual");
            Console.WriteLine("0. Salir");

            Console.Write("Seleccione una opción: ");
            string op = Console.ReadLine() ?? "";

            switch (op)
            {
                case "1":
                    Console.Write("Nombre: ");
                    string nombre = Console.ReadLine() ?? "";

                    Console.Write("Departamento: ");
                    string depto = Console.ReadLine() ?? "";

                    Console.Write("Posición: ");
                    string pos = Console.ReadLine() ?? "";

                    empRepo.Agregar(new Empleado
                    {
                        Nombre = nombre,
                        Departamento = depto,
                        Posicion = pos
                    });

                    Console.WriteLine("Empleado agregado.");
                    break;

                case "2":
                    foreach (var e in empRepo.ObtenerTodos())
                    {
                        Console.WriteLine($"{e.Id} - {e.Nombre} - Activo: {e.Activo}");
                    }
                    break;

                case "3":
                    Console.Write("ID del empleado: ");
                    if (int.TryParse(Console.ReadLine(), out int idActualizar))
                    {
                        var emp = empRepo.ObtenerPorId(idActualizar);

                        if (emp != null)
                        {
                            Console.Write("Nuevo nombre: ");
                            emp.Nombre = Console.ReadLine() ?? "";

                            Console.Write("Nuevo departamento: ");
                            emp.Departamento = Console.ReadLine() ?? "";

                            Console.Write("Nueva posición: ");
                            emp.Posicion = Console.ReadLine() ?? "";

                            empRepo.Actualizar(emp);
                            Console.WriteLine("Empleado actualizado.");
                        }
                        else
                        {
                            Console.WriteLine("Empleado no encontrado.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("ID inválido.");
                    }
                    break;

                case "4":
                    Console.Write("ID del empleado: ");
                    if (int.TryParse(Console.ReadLine(), out int idDesactivar))
                    {
                        empRepo.Desactivar(idDesactivar);
                        Console.WriteLine("Empleado desactivado.");
                    }
                    else
                    {
                        Console.WriteLine("ID inválido.");
                    }
                    break;

                case "5":
                    Console.Write("ID del empleado: ");
                    if (int.TryParse(Console.ReadLine(), out int idEntrada))
                    {
                        fichRepo.RegistrarEntrada(idEntrada);
                        Console.WriteLine("Entrada registrada.");
                    }
                    else
                    {
                        Console.WriteLine("ID inválido.");
                    }
                    break;

                case "6":
                    Console.Write("ID del empleado: ");
                    if (int.TryParse(Console.ReadLine(), out int idSalida))
                    {
                        fichRepo.RegistrarSalida(idSalida);
                        Console.WriteLine("Salida registrada.");
                    }
                    else
                    {
                        Console.WriteLine("ID inválido.");
                    }
                    break;

                case "7":
                    Console.Write("Mes (1-12): ");
                    bool mesValido = int.TryParse(Console.ReadLine(), out int mes);

                    Console.Write("Año: ");
                    bool añoValido = int.TryParse(Console.ReadLine(), out int año);

                    if (mesValido && añoValido)
                    {
                        service.ReporteMensual(mes, año);
                    }
                    else
                    {
                        Console.WriteLine("Datos inválidos.");
                    }
                    break;

                case "0":
                    Console.WriteLine("Saliendo...");
                    return;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }
    }
}