namespace SGE.Dominio.Comun;

public abstract class EntidadComun : Entidad
{
    public DateTime FechaCreacion {get; private set;}
    public DateTime FechaUltimaModificacion {get; private set;}
    public Guid UsuarioUltimoCambio {get; private set;}

    protected EntidadComun() {}

    protected EntidadComun(Guid id, DateTime FC, DateTime FUL, Guid ultC) : base(id)
    {

        if(ultC == Guid.Empty)
        {
            throw new DominioException("El id de usuario no puede estar vacío.");
        }

        if(FC > FUL)
        {
            throw new DominioException("La fecha de modificación no puede ser menor a la fecha de creación.");
        }
        
        FechaCreacion = FC;
        FechaUltimaModificacion = FUL;
        UsuarioUltimoCambio = ultC;
    }

    protected void ActualizarDatos(DateTime FUL, Guid ultC)
    {
        if (ultC == Guid.Empty)
        {
            throw new DominioException ("El ID no puede estar vacío.");
        }

        if (FechaCreacion > FUL)
        {
            throw new DominioException("La fecha de modificación no puede ser menor a la fecha de creación.");
        }

        FechaUltimaModificacion = FUL;
        UsuarioUltimoCambio = ultC;
    }
}