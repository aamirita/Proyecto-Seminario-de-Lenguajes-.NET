using SGE.Aplicacion;
using SGE.Dominio;

namespace SGE.Infraestructura;

public class Repository<T> : IRepository<T> where T : Entidad
{

    protected readonly SgeContext context;

    public Repository(SgeContext context)
    {
        this.context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Agregar(T entidad)
    {
        if (entidad == null)
        {
            throw new ArgumentNullException(nameof(entidad), "La entidad no puede ser nula");
        }
        
        context.Set<T>().Add(entidad);
    }

    public void Eliminar(Guid id)
    {
        var entidad = context.Set<T>().Find(id);
        if (entidad == null)
        {
            throw new RepositorioException($"No se encontró la entidad con ID: {id} para eliminar");
        }

        context.Set<T>().Remove(entidad);
    }

    public T? ObtenerPorID(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("El ID no puede ser vacío", nameof(id));
        }

        return context.Set<T>().Find(id);
    }

    public IEnumerable<T> ObtenerTodos()
    {
        return context.Set<T>().ToList();
    }
}