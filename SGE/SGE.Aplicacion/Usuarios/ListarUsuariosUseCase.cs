using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Usuarios;

public class ListarUsuariosUseCase(IUsuarioRepository repositorio)
{
    public ListarUsuariosResponse Ejecutar(ListarUsuariosRequest request, Guid id)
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

        IEnumerable<UsuarioDTO> listado = repositorio.ObtenerTodos().Select(u => new UsuarioDTO(u.Id, 
        u.Nombre, u.CorreoElectronico.ToString(), u.EsAdministrador));

        return new ListarUsuariosResponse(listado);
    }
}