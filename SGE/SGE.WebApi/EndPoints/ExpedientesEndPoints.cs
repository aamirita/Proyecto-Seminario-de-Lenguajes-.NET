using System.Security.Claims;
using SGE.Aplicacion;
using SGE.Aplicacion.Expedientes;
using SGE.Dominio.Expedientes;
namespace SGE.WebApi;

public static class ExpedientesEndPoints
{
    public static void MapExpedientesEndpoints(this IEndpointRouteBuilder app)
    {
        var expedientesApi = app.MapGroup("/api/expedientes").WithTags("Gestión de expedientes"); 


        expedientesApi.MapPost("/", (
        AgregarExpedienteRequest request,
        ClaimsPrincipal user,
        AgregarExpedienteUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Created($"/api/expedientes/{response.Id}", response);
        }).RequireAuthorization();


        expedientesApi.MapPut("/{expedienteId:guid}/estado", (
        Guid expedienteId,
        CambiarEstadoExpedienteRequest request, 
        ClaimsPrincipal user, 
        CambiarEstadoExpedienteUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            if (expedienteId != request.Id)
            {
                return Results.BadRequest();
            }

            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Ok(response);
        }).RequireAuthorization();


        expedientesApi.MapPut("/{expedienteId:guid}/caratula", (
        Guid expedienteId,
        ModificarCaratulaExpedienteRequest request, 
        ClaimsPrincipal user, 
        ModificarCaratulaExpedienteUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            if (expedienteId != request.Id)
            {
                return Results.BadRequest();
            }

            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Ok(response);
        }).RequireAuthorization();


        expedientesApi.MapDelete("/{expedienteId:guid}", (
        Guid expedienteId, 
        ClaimsPrincipal user, 
        EliminarExpedienteUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            var request = new EliminarExpedienteRequest(expedienteId);
            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Ok(response);
        }).RequireAuthorization();


        expedientesApi.MapGet("/", (ListarTodosLosExpedientesUseCase useCase) =>
        {
            var request = new ListarTodosLosExpedientesRequest();
            var response = useCase.Ejecutar(request);
            return Results.Ok(response);
        }).RequireAuthorization();


        expedientesApi.MapGet("/{expedienteId:guid}", (
        Guid expedienteId, 
        ObtenerExpedienteYSusTramitesUseCase useCase) =>
        {
            var request = new ObtenerExpedienteYSusTramitesRequest(expedienteId);
            var response = useCase.Ejecutar(request);
            return Results.Ok(response);
        }).RequireAuthorization();

    }
}