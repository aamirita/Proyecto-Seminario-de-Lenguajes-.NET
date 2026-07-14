using SGE.Dominio.Comun;
using SGE.Dominio.Tramites;

namespace SGE.Dominio.Expedientes;

public class Expediente : EntidadComun
{
    public Caratula Caratula {get; private set;} = null!;
    public Estado Estado {get; private set;}

    public Expediente(Caratula C, DateTime FC, Guid ultC) : base(Guid.NewGuid(), FC, FC, ultC)
    {
        Estado = Estado.RecienIniciado;
        Caratula = C ?? throw new DominioException("La caratula es obligatoria.");
    }

    protected Expediente() { }

    public void ModificarCaratula(Caratula C, Guid ultC, DateTime FUL)
    {
        Caratula = C ?? throw new DominioException("La caratula no puede estar vacía.");
        ActualizarDatos(FUL, ultC);
    }

    public void CambiarEstado(Estado estado, Guid ultC, DateTime FUL)
    {
        if(!Enum.IsDefined(typeof(Estado), estado))
        {
            throw new DominioException("El estado ingresado no corresponde al de un expediente válido");
        }

        Estado = estado;
        ActualizarDatos(FUL, ultC);
    }

    public bool ActualizarEstado(Etiqueta? e, Guid ultC, DateTime FUL)
    {
        Estado ini = Estado;
        if (e == null)
        {
            Estado = Estado.RecienIniciado;
        }
        switch (e)
        {
            case Etiqueta.Resolucion:
            Estado = Estado.ConResolucion;
            break;

            case Etiqueta.PaseAEstudio:
            Estado = Estado.ParaResolver;
            break;

            case Etiqueta.PaseAlArchivo:
            Estado = Estado.Finalizado;
            break;
        
        }
        if (ini != Estado)
        {
            ActualizarDatos(FUL, ultC);
        }
        return ini != Estado;
    }
}
