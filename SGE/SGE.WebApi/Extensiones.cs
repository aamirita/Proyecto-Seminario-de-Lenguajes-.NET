using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using SGE.Aplicacion.Usuarios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
namespace SGE.WebApi;

public static class Extensiones
{
    public static IServiceCollection AddAutorizacionJWT(this IServiceCollection servicios,
    IConfiguration configuration)
    {
        servicios.AddScoped<ITokenProvider, JwtTokenProvider>();

        servicios.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opciones =>
        {
            opciones.TokenValidationParameters = new TokenValidationParameters
            {
            ValidateIssuer = true, 
            ValidateAudience = true,
            ValidateLifetime = true, 
            ValidateIssuerSigningKey = true, 
            ValidIssuer = configuration["Jwt:Issuer"],
            ValidAudience = configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
            };
        });

        servicios.AddAuthorization();

        return servicios;
    }
    
    public static IServiceCollection AddManejoDeExcepciones(this IServiceCollection servicios)
    {
        servicios.AddProblemDetails();
        servicios.AddExceptionHandler<ManejadorDeExcepcionesGlobales>();

        return servicios;
    }

}