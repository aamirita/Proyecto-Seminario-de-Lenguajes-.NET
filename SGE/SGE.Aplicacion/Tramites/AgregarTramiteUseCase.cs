using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Aplicacion.Expedientes;
using SGE.Dominio;
using SGE.Dominio.Comun;
using SGE.Dominio.Tramites;
using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Tramites;

public class AgregarTramiteUseCase(ITramiteRepository repositorioT, IAutorizacionService autorizacion, ActualizacionEstadoExpedienteService actualizacion, ITimeProvider tiempo, IUnidadDeTrabajo uow)
{
    public AgregarTramiteResponse Ejecutar(AgregarTramiteRequest request, Guid IdUsuario)
    {
        if(!autorizacion.PoseeElPermiso(IdUsuario, Permiso.TramiteAlta))
        {
            throw new AutorizacionException("El usuario no puede realizar esa acción.");
        }

        if(!Enum.IsDefined(typeof(Etiqueta), request.Etiqueta))
        {
            throw new DominioException("La etiqueta ingresada no corresponde a la de un trámite válido.");
        }

        ContenidoTramite contenido = new ContenidoTramite(request.Contenido);
        Tramite tramite = new Tramite(request.IdExpediente, contenido, tiempo.Obtener(), Enum.Parse<Etiqueta>(request.Etiqueta), IdUsuario);

        repositorioT.Agregar(tramite);

        uow.Guardar();

        if(actualizacion.Ejecutar(request.IdExpediente, IdUsuario))
        {
            uow.Guardar();
        }

        return new AgregarTramiteResponse(tramite.Id);
    }
}