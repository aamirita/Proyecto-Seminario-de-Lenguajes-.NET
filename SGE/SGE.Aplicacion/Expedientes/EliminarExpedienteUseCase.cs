using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Aplicacion.Tramites;
using SGE.Dominio;
using SGE.Dominio.Expedientes;
using SGE.Dominio.Tramites;
using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Expedientes;

public class EliminarExpedienteUseCase(IExpedienteRepository repositorioE, ITramiteRepository repositorioT, IAutorizacionService autorizacion, IUnidadDeTrabajo uow)
{
    public EliminarExpedienteResponse Ejecutar (EliminarExpedienteRequest request, Guid IdUsuario)
    {
        if(!autorizacion.PoseeElPermiso(IdUsuario, Permiso.ExpedienteBaja))
        {
            throw new AutorizacionException("El usuario no tiene permitido realizar esa acción.");
        }
        
        Expediente? expediente = repositorioE.ObtenerPorID(request.Id);

        if (expediente == null)
        {
            throw new EntidadNoEncontradaException("La entidad que desea modificar no existe.");
        }

        IEnumerable<Tramite> lista = repositorioT.ObtenerPorExpedienteID(request.Id);

        foreach(Tramite t in lista)
        {
            repositorioT.Eliminar(t.Id);
        }

        repositorioE.Eliminar(request.Id);

        uow.Guardar();

        return new EliminarExpedienteResponse(request.Id);
    }
}