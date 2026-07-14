namespace SGE.Aplicacion.Tramites;

public record class TramiteDTO(Guid Id, Guid ExpedienteID, string Etiqueta, string Contenido, DateTime FechaCreacion, DateTime FechaUltimaModificacion, Guid UsuarioUltimoCambio);

public record class AgregarTramiteRequest(Guid IdExpediente, string Contenido, string Etiqueta);

public record class AgregarTramiteResponse(Guid Id);

public record class EliminarTramiteRequest(Guid Id);

public record class EliminarTramiteResponse(Guid Id);

public record class ModificarContenidoTramiteRequest(Guid Id, string Contenido);

public record class ModificarContenidoTramiteResponse(Guid Id);

public record class CambiarEtiquetaTramiteRequest(Guid Id, string Etiqueta);

public record class CambiarEtiquetaTramiteResponse(Guid Id);

public record class ListarTramitesPorExpedienteIDRequest(Guid Id);

public record class ListarTramitesPorExpedienteIDResponse(IEnumerable<TramiteDTO> Tramites);

