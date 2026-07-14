using SGE.Dominio.Tramites;

namespace SGE.Aplicacion.Tramites;

public interface ITramiteRepository : IRepository<Tramite>
{
    public IEnumerable<Tramite> ObtenerPorExpedienteID(Guid id);
}