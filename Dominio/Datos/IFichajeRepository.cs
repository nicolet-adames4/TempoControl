public interface IFichajeRepository
{
    void RegistrarEntrada(int empleadoId);
    void RegistrarSalida(int empleadoId);
    List<RegistroFichaje> ObtenerPorMes(int mes, int año);
}