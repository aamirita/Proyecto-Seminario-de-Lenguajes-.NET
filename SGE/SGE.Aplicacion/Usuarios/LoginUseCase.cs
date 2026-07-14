using SGE.Aplicacion.Autorizacion;
using SGE.Dominio.Comun;
using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Usuarios;

public class LoginUseCase(IUsuarioRepository repositorio, IConversorService conversor, ITokenProvider tokenProvider)
{
    public LoginResponse Ejecutar(LoginRequest request)
    {
        Email ingresado;
        try
        {
            ingresado =  Email.Parse(request.Email);
        }
        catch (DominioException)
        {
            throw new AutorizacionException("Los datos ingresados son incorrectos.");
        }

        Usuario? usuario = repositorio.ObtenerPorEmail(ingresado);

        string contraseña = conversor.Convertir(request.Contraseña);

        if (usuario == null || usuario.ContraseñaHash != contraseña)
        {
            throw new AutorizacionException("Email o contraseña incorrectos.");
        }

        var token = tokenProvider.GenerarToken(usuario);
        return new LoginResponse(token);
    }
}