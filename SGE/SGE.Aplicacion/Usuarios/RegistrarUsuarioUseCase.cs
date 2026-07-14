using SGE.Dominio.Comun;
using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Usuarios;

public class RegistrarUsuarioUseCase(IUsuarioRepository repositorio, IConversorService conversor, IUnidadDeTrabajo uow)
{
    public RegistrarUsuarioResponse Ejecutar(RegistrarUsuarioRequest request)
    {
        Email ingresado;
        try
        {
            ingresado = Email.Parse(request.Email);
        }
        catch (DominioException)
        {
            throw new DominioException("Los datos ingresados son inválidos.");
        }

        Usuario? usuario = repositorio.ObtenerPorEmail(ingresado);

        if(usuario != null)
        {
            throw new DominioException("El Email ya está registrado.");
        }

        string contraseña = conversor.Convertir(request.Contraseña);

        Usuario nuevo = new Usuario(request.Nombre, ingresado, contraseña, false);

        repositorio.Agregar(nuevo);

        uow.Guardar();

        return new RegistrarUsuarioResponse(nuevo.Id);
    }
}