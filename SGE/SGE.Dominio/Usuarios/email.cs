using SGE.Dominio.Comun;

namespace SGE.Dominio.Usuarios;

public record class Email
{
    public string Cuenta { get; private init; } = "";
    public string Dominio { get; private init; } = "";

    public Email(string cuenta, string dominio)
    {
        if (string.IsNullOrWhiteSpace(cuenta) || string.IsNullOrWhiteSpace(dominio))
        {
            throw new DominioException("La cuenta y el dominio son obligatorios en las direcciones de email");
        }
        Cuenta = cuenta;
        Dominio = dominio;
    }

    protected Email() { }

    public static Email Parse(string correo)
    {
        if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@'))
        {
            throw new DominioException("El formato del email es inválido.");
        }

        var partes = correo.Split('@');

        if (string.IsNullOrWhiteSpace(partes[0]) || string.IsNullOrWhiteSpace(partes[1]))
        {
            throw new DominioException("El formato del email es inválido.");
        }

        return new Email(partes[0], partes[1]);
    }

    public override string ToString()
    {
        return $"{Cuenta}@{Dominio}";
    }
}