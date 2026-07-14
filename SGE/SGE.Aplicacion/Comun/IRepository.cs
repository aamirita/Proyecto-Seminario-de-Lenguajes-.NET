namespace SGE.Aplicacion;

public interface IRepository<T>
{
    void Agregar(T entidad);
    void Eliminar(Guid id);
    T? ObtenerPorID(Guid id);
    IEnumerable<T> ObtenerTodos();
}