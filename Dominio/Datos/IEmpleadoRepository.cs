public interface IEmpleadoRepository
{
    void Agregar(Empleado emp);
    List<Empleado> ObtenerTodos();
    Empleado ObtenerPorId(int id);
    void Actualizar(Empleado emp);
    void Desactivar(int id);
}