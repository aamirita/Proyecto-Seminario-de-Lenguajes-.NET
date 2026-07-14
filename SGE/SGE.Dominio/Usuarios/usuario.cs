using SGE.Dominio.Comun;

namespace SGE.Dominio.Usuarios;

public class Usuario : Entidad
{
    public string Nombre { get; private set;} = null!;
    public Email CorreoElectronico {get; private set;} = null!;
    public string ContraseñaHash { get; private set;} = null!;
    public bool EsAdministrador {get; private set;}
    private readonly List<Permiso> permisos = new();
    public IReadOnlyCollection<Permiso> Permisos => permisos.AsReadOnly();
    

    public Usuario(string nombre, Email correo, string contraseñaHash, bool admin) : base(Guid.NewGuid())
    {

        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new DominioException("El nombre no puede estar vacío.");
        }

        if (correo == null)
        {
            throw new DominioException("El Correo Electronico ingresado es inválido.");
        }

        if (string.IsNullOrWhiteSpace(contraseñaHash))
        {
            throw new DominioException("La contraseña ingresada es inválida.");
        }

        Nombre = nombre;
        EsAdministrador = admin;
        ContraseñaHash = contraseñaHash;
        CorreoElectronico = correo;
    }

    protected Usuario() { }

    public void AgregarPermiso(Permiso permiso)
    {
        if(!Enum.IsDefined(typeof(Permiso), permiso))
        {
            throw new DominioException("El permiso ingresado es inválido.");
        }

        if (!permisos.Contains(permiso))
        {
            permisos.Add(permiso);
        }
    }

    public void EliminarPermiso(Permiso permiso)
    {
        if(!Enum.IsDefined(typeof(Permiso), permiso))
        {
            throw new DominioException("El permiso ingresado es inválido.");
        }

        if (permisos.Contains(permiso))
        {
            permisos.Remove(permiso);
        }
    }

    public void ModificarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new DominioException("El nombre no puede estar vacío.");
        }

        Nombre = nombre;
    }

    public void ModificarContraseña(string contraseñaHash)
    {
        if (string.IsNullOrWhiteSpace(contraseñaHash))
        {
            throw new DominioException("La contraseña ingresada es inválida.");
        }

        ContraseñaHash = contraseñaHash;
    }

    public void ModificarEmail(Email email)
    {
        if (email == null)
        {
            throw new DominioException("El Correo Electronico ingresado es inválido.");
        }

       CorreoElectronico = email;
    }
}