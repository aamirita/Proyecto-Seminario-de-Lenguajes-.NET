using SGE.Dominio.Comun;

namespace SGE.Dominio;

public abstract class Entidad
{
    public Guid Id {get; private set;} 

    protected Entidad(){ }

    protected Entidad(Guid id)
    {
        if(id == Guid.Empty)
        {
            throw new DominioException("El id de la entidad no puede estar vacío.");
        }
        Id = id;
    }

}