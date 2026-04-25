public class FichajeService
{
    private IFichajeRepository repo;

    public FichajeService(IFichajeRepository repo)
    {
        this.repo = repo;
    }

    public void ReporteMensual(int mes, int año)
    {
        var registros = repo.ObtenerPorMes(mes, año);

        var agrupado = registros.GroupBy(r => r.EmpleadoId);

        foreach (var grupo in agrupado)
        {
            double horas = 0;
            int dias = 0;

            foreach (var r in grupo)
            {
                if (r.FechaSalida != null)
                {
                    horas += (r.FechaSalida.Value - r.FechaEntrada).TotalHours;
                    dias++;
                }
            }

            Console.WriteLine($"Empleado ID: {grupo.Key}");
            Console.WriteLine($"Días: {dias}");
            Console.WriteLine($"Horas: {horas:F2}");
        }
    }
}