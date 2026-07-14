using SGE.Aplicacion.Usuarios;
using SGE.Dominio.Usuarios;

namespace SGE.Infraestructura;

public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(SgeContext context) : base(context) { }

    public Usuario? ObtenerPorEmail(Email email)
    {
        return context.Set<Usuario>().FirstOrDefault(u => u.CorreoElectronico.Cuenta == email.Cuenta && u.CorreoElectronico.Dominio == email.Dominio);
    }
}