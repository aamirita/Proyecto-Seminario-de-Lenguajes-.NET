using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion;
using SGE.Aplicacion.Expedientes;
using SGE.Aplicacion.Tramites;
using SGE.Aplicacion.Usuarios;
using SGE.Aplicacion.Comun;
namespace SGE.Infraestructura;

public static class Extensiones
{
    public static IServiceCollection AddInfraestructura(this IServiceCollection servicios,
    IConfiguration configuration)
    {

        var connectionString = configuration.GetConnectionString("SgeDb");
        servicios.AddDbContext<SgeContext>(opciones =>
        opciones.UseSqlite(connectionString));

        servicios.AddScoped<IAutorizacionService, AutorizacionService>();
        servicios.AddScoped<IConversorService, ConversorService>();
        servicios.AddScoped<ITimeProvider, ProveedorTiempo>();

        servicios.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        servicios.AddScoped<IExpedienteRepository, ExpedienteRepository>();
        servicios.AddScoped<ITramiteRepository, TramiteRepository>();
        servicios.AddScoped<IUsuarioRepository, UsuarioRepository>();
        
        return servicios;
    }
}