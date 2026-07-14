using SGE.Dominio.Comun;

namespace SGE.Dominio.Tramites;

public class Tramite : EntidadComun
{
    public Guid ExpedienteId {get; private set;}
    public Etiqueta Etiqueta {get; private set;}
    public ContenidoTramite Contenido {get; private set;} = null!;
    
    public Tramite(Guid idExp, ContenidoTramite C, DateTime FC, Etiqueta etiqueta, Guid ultC) : base(Guid.NewGuid(), FC, FC, ultC)
    {
        if(!Enum.IsDefined(typeof(Etiqueta), etiqueta))
        {
            throw new DominioException("La etiqueta ingresada no corresponde a la de un trámite válido.");
        }

        if(idExp == Guid.Empty)
        {
            throw new DominioException("El id del expediente no puede estar vacío.");
        }

        Etiqueta = etiqueta;
        Contenido = C ?? throw new DominioException("El contenido de un trámite no puede estar vacío");
        ExpedienteId = idExp;
    }

    protected Tramite() {}

    public void ModificarContenido(ContenidoTramite C, DateTime FUL, Guid ultC)
    {
        Contenido = C ?? throw new DominioException("El contenido de un trámite no puede ser vacío");
        ActualizarDatos(FUL, ultC);
    }

    public void CambiarEtiqueta(Etiqueta e, DateTime FUL, Guid ultC)
    {
        if(!Enum.IsDefined(typeof(Etiqueta), e))
        {
            throw new DominioException("La etiqueta ingresada no corresponde a la de un trámite válido.");
        }

        Etiqueta = e;

        ActualizarDatos(FUL, ultC);
    }
}