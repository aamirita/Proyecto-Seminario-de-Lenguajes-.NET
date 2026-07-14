using SGE.Dominio.Usuarios;

namespace SGE.Aplicacion.Usuarios;

public record class UsuarioDTO(Guid Id, string Nombre, string Email, bool Admin);

public record class LoginRequest(string Email, string Contraseña);

public record class LoginResponse(string Token);

public record class RegistrarUsuarioRequest(string Email, string Nombre, string Contraseña);

public record class RegistrarUsuarioResponse(Guid Id);

public record class ModificarMisDatosRequest(string? Nombre, string? Email, string? Contraseña);

public record class ModificarMisDatosResponse(Guid Id);

public record class ListarUsuariosRequest();

public record class ListarUsuariosResponse(IEnumerable<UsuarioDTO> Usuarios);

public record class EliminarUsuarioRequest(Guid Id);

public record class EliminarUsuarioResponse(Guid Id);

public record class ModificarPermisosRequest(Guid Id, string Permiso, bool Agregar);

public record class ModificarPermisosResponse(Guid Id);
