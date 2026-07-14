using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Dominio;
using SGE.Dominio.Tramites;
using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Tramites;

public class EliminarTramiteUseCase(ITramiteRepository repositorio, IAutorizacionService autorizacion, ActualizacionEstadoExpedienteService actualizacion, IUnidadDeTrabajo uow)
{
    public EliminarTramiteResponse Ejecutar(EliminarTramiteRequest request, Guid IdUsuario)
    {
        if(!autorizacion.PoseeElPermiso(IdUsuario, Permiso.TramiteBaja))
        {
            throw new AutorizacionException("El usuario no tiene permitido realizar esa acción.");
        }

        Tramite? tramite = repositorio.ObtenerPorID(request.Id);

        if(tramite == null)
        {
            throw new EntidadNoEncontradaException("No se encontró la entidad que desea eliminar.");
        }

        repositorio.Eliminar(request.Id);

        uow.Guardar();

        if(actualizacion.Ejecutar(tramite.ExpedienteId, IdUsuario))
        {
            uow.Guardar();
        }

        return new EliminarTramiteResponse(request.Id);
    }
}