using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Dominio;
using SGE.Dominio.Comun;
using SGE.Dominio.Tramites;
using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Tramites;

public class CambiarEtiquetaTramiteUseCase(ITramiteRepository repositorio, IAutorizacionService autorizacion, ActualizacionEstadoExpedienteService actualizacion, ITimeProvider tiempo, IUnidadDeTrabajo uow)
{
    public CambiarEtiquetaTramiteResponse Ejecutar (CambiarEtiquetaTramiteRequest request, Guid IdUsuario)
    {
        if (!autorizacion.PoseeElPermiso(IdUsuario, Permiso.TramiteModificacion))
        {
            throw new AutorizacionException("El usuario no puede realizar esa acción.");
        }

        Tramite? tramite = repositorio.ObtenerPorID(request.Id);

        if (tramite == null)
        {
            throw new EntidadNoEncontradaException("La entidad que desea modficar no existe.");
        }

        if(!Enum.IsDefined(typeof(Etiqueta), request.Etiqueta))
        {
            throw new DominioException("La etiqueta ingresada no corresponde a un trámite válido.");
        }

        tramite.CambiarEtiqueta(Enum.Parse<Etiqueta>(request.Etiqueta), tiempo.Obtener(), IdUsuario);

        uow.Guardar();

        if(actualizacion.Ejecutar(tramite.ExpedienteId, IdUsuario))
        {
            uow.Guardar();
        }

        return new CambiarEtiquetaTramiteResponse(tramite.Id);
    }
}