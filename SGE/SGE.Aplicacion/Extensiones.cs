using Microsoft.Extensions.DependencyInjection;
using SGE.Aplicacion.Expedientes;
using SGE.Aplicacion.Tramites;
using SGE.Aplicacion.Usuarios;
namespace SGE.Aplicacion;
public static class Extensiones
{
    public static IServiceCollection AddAplicacion(this IServiceCollection servicios)
    {
        servicios.AddScoped<AgregarExpedienteUseCase>();
        servicios.AddScoped<CambiarEstadoExpedienteUseCase>();
        servicios.AddScoped<EliminarExpedienteUseCase>();
        servicios.AddScoped<ListarTodosLosExpedientesUseCase>();
        servicios.AddScoped<ModificarCaratulaExpedienteUseCase>();
        servicios.AddScoped<ObtenerExpedienteYSusTramitesUseCase>();
        servicios.AddScoped<ActualizacionEstadoExpedienteService>();
        servicios.AddScoped<AgregarTramiteUseCase>();
        servicios.AddScoped<CambiarEtiquetaTramiteUseCase>();
        servicios.AddScoped<EliminarTramiteUseCase>();
        servicios.AddScoped<ListarTramitesPorExpedienteIDUseCase>();
        servicios.AddScoped<ModificarContenidoTramiteUseCase>();
        servicios.AddScoped<EliminarUsuarioUseCase>();
        servicios.AddScoped<ListarUsuariosUseCase>();
        servicios.AddScoped<LoginUseCase>();
        servicios.AddScoped<ModificarMisDatosUseCase>();
        servicios.AddScoped<ModificarPermisosUseCase>();
        servicios.AddScoped<RegistrarUsuarioUseCase>();
        return servicios;
    }

}
