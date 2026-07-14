using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Dominio;
using SGE.Dominio.Tramites;
using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Tramites;

public class ModificarContenidoTramiteUseCase(ITramiteRepository repositorio, IAutorizacionService autorizacion, ITimeProvider tiempo, IUnidadDeTrabajo uow)
{
    public ModificarContenidoTramiteResponse Ejecutar (ModificarContenidoTramiteRequest request, Guid IdUsuario)
    {
        if (!autorizacion.PoseeElPermiso(IdUsuario, Permiso.TramiteModificacion))
        {
            throw new AutorizacionException("El usuario no puede realizar esa acción.");
        }

        Tramite? tramite = repositorio.ObtenerPorID(request.Id);

        if (tramite == null)
        {
            throw new EntidadNoEncontradaException("No se encontró la entidad que desea modificar.");
        }

        ContenidoTramite contenido = new ContenidoTramite(request.Contenido);
        tramite.ModificarContenido(contenido, tiempo.Obtener(), IdUsuario);

        uow.Guardar();

        return new ModificarContenidoTramiteResponse(tramite.Id);
    }
}