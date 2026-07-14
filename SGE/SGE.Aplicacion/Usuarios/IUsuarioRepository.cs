using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Usuarios;

public interface IUsuarioRepository : IRepository<Usuario>
{
    public Usuario? ObtenerPorEmail(Email email);
}