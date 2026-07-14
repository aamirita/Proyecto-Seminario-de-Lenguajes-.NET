using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Dominio.Comun;
using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Usuarios;

public class ModificarPermisosUseCase(IUsuarioRepository repositorio, IUnidadDeTrabajo uow)
{
    public ModificarPermisosResponse Ejecutar(ModificarPermisosRequest request, Guid id)
    {
        Usuario? usuario = repositorio.ObtenerPorID(id);

        if (usuario == null)
        {
            throw new EntidadNoEncontradaException("Usuario no encontrado.");
        }

        if (!usuario.EsAdministrador)
        {
            throw new AutorizacionException("Solo los administradores pueden realizar esta operacion.");
        }

        Usuario? buscado = repositorio.ObtenerPorID(request.Id);

        if (buscado == null)
        {
            throw new EntidadNoEncontradaException("Usuario no encontrado.");
        }

        if(!Enum.IsDefined(typeof(Permiso), request.Permiso))
        {
            throw new DominioException("El permiso ingresado es inválido.");
        }

        if (request.Agregar)
        {
            buscado.AgregarPermiso(Enum.Parse<Permiso>(request.Permiso));
        }
        else
        {
            buscado.EliminarPermiso(Enum.Parse<Permiso>(request.Permiso));
        }

        uow.Guardar();

        return new ModificarPermisosResponse(request.Id);
    }
}