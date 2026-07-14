using System.Security.Claims;
using SGE.Aplicacion.Usuarios;
using SGE.Dominio.Usuarios;
namespace SGE.WebApi;

public static class UsuariosEndpoints
{
    public static void MapUsuariosEndpoints(this IEndpointRouteBuilder app)
    {
        var usuariosApi = app.MapGroup("/api/usuarios").WithTags("Gestión de Usuarios"); 


        usuariosApi.MapDelete("/{usuarioId:guid}", (
        Guid usuarioId, 
        ClaimsPrincipal user, 
        EliminarUsuarioUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            var request = new EliminarUsuarioRequest(usuarioId);
            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Ok(response);
        }).RequireAuthorization();


        usuariosApi.MapGet("/", (
        ClaimsPrincipal user, 
        ListarUsuariosUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            var request = new ListarUsuariosRequest();
            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Ok(response);
        }).RequireAuthorization();


        usuariosApi.MapPost("/", (
        RegistrarUsuarioRequest request,
        RegistrarUsuarioUseCase useCase) =>
        {
            var response = useCase.Ejecutar(request);

            return Results.Created($"/api/usuarios/{response.Id}", response);
        });


        usuariosApi.MapPut("/mis-datos", (
        ModificarMisDatosRequest request,
        ClaimsPrincipal user,
        ModificarMisDatosUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Ok(response);
        }).RequireAuthorization();


        usuariosApi.MapPut("/{usuarioId:guid}/permisos", (
        Guid usuarioId,
        ModificarPermisosRequest request,
        ClaimsPrincipal user,
        ModificarPermisosUseCase useCase) =>
        {
            var IdExtraido = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(IdExtraido!);

            if (usuarioId != request.Id) 
            {
                return Results.BadRequest();
            }

            var response = useCase.Ejecutar(request, idUsuario);

            return Results.Ok(response);
        }).RequireAuthorization();

    }
}