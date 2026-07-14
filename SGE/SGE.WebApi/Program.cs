using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using SGE.Infraestructura;
using SGE.Aplicacion;
using SGE.WebApi;
using SGE.Aplicacion.Usuarios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi()
.AddAplicacion()
.AddInfraestructura(builder.Configuration)
.AddAutorizacionJWT(builder.Configuration)
.AddManejoDeExcepciones();

var app = builder.Build();

app.UseExceptionHandler();

app.UseAuthentication();

app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); 
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SgeContext>();
    var conversor = scope.ServiceProvider.GetRequiredService<IConversorService>();
    SgeSqlite.Inicializar(context, conversor);
}

app.MapGet("/", () => "Sistema Gestión Expedientes");

app.MapLoginEndpoint();
app.MapExpedientesEndpoints();
app.MapTramitesEndpoints();
app.MapUsuariosEndpoints();

app.Run();
