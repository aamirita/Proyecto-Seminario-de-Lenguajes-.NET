using System.Security.Claims;
using SGE.Aplicacion.Tramites;
using SGE.Dominio.Tramites;
namespace SGE.WebApi;

public static class TramitesEndPoints
{
    public static void MapTramitesEndpoints(this IEndpointRouteBuilder app)
    {
        var tramitesApi = app.MapGroup("/api/tramites").WithTags("Gestión de tramites"); 

        tramitesApi.MapPost("/", (
        AgregarTramiteRequest request,
        ClaimsPrincipal user,
        AgregarTramiteUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Created($"/api/tramites/{response.Id}", response);
        }).RequireAuthorization();


        tramitesApi.MapPut("/{tramiteId:guid}/etiqueta", (
        Guid tramiteId,
        CambiarEtiquetaTramiteRequest request, 
        ClaimsPrincipal user, 
        CambiarEtiquetaTramiteUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            if (tramiteId != request.Id)
            {
                return Results.BadRequest();
            }

            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Ok(response);
        }).RequireAuthorization();


        tramitesApi.MapPut("/{tramiteId:guid}/contenido", (
        Guid tramiteId,
        ModificarContenidoTramiteRequest request, 
        ClaimsPrincipal user, 
        ModificarContenidoTramiteUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            if (tramiteId != request.Id)
            {
                return Results.BadRequest();
            }

            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Ok(response);
        }).RequireAuthorization();


        tramitesApi.MapDelete("/{tramiteId:guid}", (
        Guid tramiteId, 
        ClaimsPrincipal user, 
        EliminarTramiteUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            var request = new EliminarTramiteRequest(tramiteId);
            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Ok(response);
        }).RequireAuthorization();
        
        
        tramitesApi.MapGet("/{expedienteId:guid}", (
        Guid expedienteId, 
        ListarTramitesPorExpedienteIDUseCase useCase) =>
        {
            var request = new ListarTramitesPorExpedienteIDRequest(expedienteId);
            var response = useCase.Ejecutar(request);
            return Results.Ok(response);
        }).RequireAuthorization();
        
    }
}