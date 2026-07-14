using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Dominio.Comun;
using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Usuarios;

public class ModificarMisDatosUseCase(IUsuarioRepository repositorio, IConversorService conversor, IUnidadDeTrabajo uow)
{
    public ModificarMisDatosResponse Ejecutar(ModificarMisDatosRequest request, Guid id)
    {
        Usuario? usuario = repositorio.ObtenerPorID(id);

        if (usuario == null)
        {
            throw new EntidadNoEncontradaException("No se encontró el usuario que desea modificar.");
        }

        if (!string.IsNullOrWhiteSpace(request.Nombre))
        {
            usuario.ModificarNombre(request.Nombre);
        }

        if (!string.IsNullOrWhiteSpace(request.Contraseña))
        {
            usuario.ModificarContraseña(conversor.Convertir(request.Contraseña));
        }

        if (!string.IsNullOrWhiteSpace(request.Email))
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

            Usuario? existente = repositorio.ObtenerPorEmail(ingresado);

            if (existente != null && existente.Id != id)
            {
                throw new DominioException("El Email ya está registrado.");
            }
            
            usuario.ModificarEmail(ingresado);
        }

        uow.Guardar();

        return new ModificarMisDatosResponse(usuario.Id);
    }
}