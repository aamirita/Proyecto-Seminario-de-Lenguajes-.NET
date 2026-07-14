using SGE.Aplicacion.Tramites;
using SGE.Dominio.Tramites;

namespace SGE.Infraestructura;

public class TramiteRepository : Repository<Tramite>, ITramiteRepository
{
    public TramiteRepository(SgeContext context) : base(context) { }

    public IEnumerable<Tramite> ObtenerPorExpedienteID(Guid id)
    {
        return context.Set<Tramite>().Where(t => t.ExpedienteId == id).ToList();
    }
}