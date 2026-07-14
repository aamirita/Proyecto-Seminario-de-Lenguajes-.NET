using SGE.Aplicacion.Comun;
using SGE.Aplicacion.Expedientes;
using SGE.Aplicacion.Tramites;
using SGE.Dominio.Expedientes;
using SGE.Dominio.Tramites;

namespace SGE.Aplicacion;

public class ObtenerExpedienteYSusTramitesUseCase(IExpedienteRepository repositorioE, ITramiteRepository repositorioT)
{
    public ObtenerExpedienteYSusTramitesResponse Ejecutar(ObtenerExpedienteYSusTramitesRequest request)
    {
        Expediente? expediente = repositorioE.ObtenerPorID(request.Id);

        if (expediente == null)
        {
            throw new EntidadNoEncontradaException("No se encontró la entidad buscada.");
        }

        IEnumerable<Tramite> tramites = repositorioT.ObtenerPorExpedienteID(request.Id);

        ExpedienteDTO exp = new ExpedienteDTO(expediente.Id, expediente.Estado.ToString(), 
        expediente.Caratula.ToString(), expediente.FechaCreacion, expediente.FechaUltimaModificacion, 
        expediente.UsuarioUltimoCambio);

        IEnumerable<TramiteDTO> listado = tramites.Select(t => new TramiteDTO(t.Id, t.ExpedienteId, 
        t.Etiqueta.ToString(), t.Contenido.ToString(), t.FechaCreacion, t.FechaUltimaModificacion, 
        t.UsuarioUltimoCambio));
        
        return new ObtenerExpedienteYSusTramitesResponse(exp, listado);
    }
}