using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Usuarios;

public class EliminarUsuarioUseCase(IUsuarioRepository repositorio, IUnidadDeTrabajo uow)
{
    public EliminarUsuarioResponse Ejecutar(EliminarUsuarioRequest request, Guid id)
    {
        Usuario? usuario = repositorio.ObtenerPorID(id);

        if(usuario == null)
        {
            throw new EntidadNoEncontradaException("Usuario no encontrado.");
        }

        if (!usuario.EsAdministrador)
        {
            throw new AutorizacionException("Solo los administradores pueden realizar esta operación.");
        }
        
        //En caso que haya que verificar que el administrador no elimine por error su propia cuenta:
        // if (id == request.id)
        // {
        //     throw new DominioException("Un administrador no puede eliminar su propia cuenta.");
        // }

        Usuario? buscado = repositorio.ObtenerPorID(request.Id);

        if(buscado == null)
        {
            throw new EntidadNoEncontradaException("No se encontró la entidad que desea eliminar.");
        }

        repositorio.Eliminar(request.Id);

        uow.Guardar();

        return new EliminarUsuarioResponse(request.Id);
    }
}