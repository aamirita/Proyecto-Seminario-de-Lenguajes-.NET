using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Aplicacion.Usuarios;
using SGE.Dominio.Usuarios;

namespace SGE.Infraestructura;

public class AutorizacionService(IUsuarioRepository repositorio) : IAutorizacionService
{
    public bool PoseeElPermiso(Guid id, Permiso permiso)
    {
        Usuario? usuario = repositorio.ObtenerPorID(id);

        if(usuario == null)
        {
            throw new EntidadNoEncontradaException("Usuario no encontrado.");
        }

        if (usuario.EsAdministrador)
        {
            return true;
        }

        if(usuario.Permisos.Contains(permiso) || ((permiso == Permiso.TramiteBaja) && usuario.Permisos.Contains(Permiso.ExpedienteBaja)))
        {
            return true;
        }

        return false;
    }
}
