using SGE.Aplicacion.Tramites;
using SGE.Dominio.Expedientes;

namespace SGE.Aplicacion.Expedientes;

public record class ExpedienteDTO(Guid Id, string Estado, string Caratula, DateTime FechaCreacion, DateTime FechaUltimaModificacion, Guid UsuarioUltimoCambio);

public record class AgregarExpedienteRequest(string Caratula);

public record class AgregarExpedienteResponse(Guid Id);

public record class EliminarExpedienteRequest(Guid Id);

public record class EliminarExpedienteResponse(Guid Id);

public record class ModificarCaratulaExpedienteRequest(Guid Id, string Caratula);

public record class ModificarCaratulaExpedienteResponse(Guid Id);

public record class CambiarEstadoExpedienteRequest(Guid Id, string Estado);

public record class CambiarEstadoExpedienteResponse(Guid Id);

public record class ListarTodosLosExpedientesRequest();

public record class ListarTodosLosExpedientesResponse(IEnumerable<ExpedienteDTO> Expedientes);

public record class ObtenerExpedienteYSusTramitesRequest(Guid Id);

public record class ObtenerExpedienteYSusTramitesResponse(ExpedienteDTO Expediente, IEnumerable<TramiteDTO> Tramites);