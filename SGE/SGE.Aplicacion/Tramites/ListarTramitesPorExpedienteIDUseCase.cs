using SGE.Dominio.Tramites;

namespace SGE.Aplicacion.Tramites;

public class ListarTramitesPorExpedienteIDUseCase(ITramiteRepository repositorio)
{
    public ListarTramitesPorExpedienteIDResponse Ejecutar(ListarTramitesPorExpedienteIDRequest request)
    {
        IEnumerable<Tramite> obtenido = repositorio.ObtenerPorExpedienteID(request.Id);

        IEnumerable<TramiteDTO> listado = obtenido.Select(t => new TramiteDTO(t.Id, t.ExpedienteId, 
        t.Etiqueta.ToString(), t.Contenido.Contenido, t.FechaCreacion, t.FechaUltimaModificacion, 
        t.UsuarioUltimoCambio));

        return new ListarTramitesPorExpedienteIDResponse(listado);
    }
}