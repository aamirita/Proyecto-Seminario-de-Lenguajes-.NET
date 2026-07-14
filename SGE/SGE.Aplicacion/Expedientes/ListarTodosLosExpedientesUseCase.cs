using SGE.Dominio.Expedientes;
namespace SGE.Aplicacion.Expedientes;

public class ListarTodosLosExpedientesUseCase(IExpedienteRepository repositorio)
{
    public ListarTodosLosExpedientesResponse Ejecutar (ListarTodosLosExpedientesRequest request)
    {
        IEnumerable<Expediente> obtenido = repositorio.ObtenerTodos();

        IEnumerable<ExpedienteDTO> listado = obtenido.Select(e => new ExpedienteDTO(e.Id, e.Estado.ToString(), 
        e.Caratula.Contenido, e.FechaCreacion, 
        e.FechaUltimaModificacion, e.UsuarioUltimoCambio));
        
        return new ListarTodosLosExpedientesResponse(listado);
    }
}