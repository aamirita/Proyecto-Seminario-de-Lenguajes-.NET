using System.Security.Cryptography;
using System.Text;
using SGE.Aplicacion.Usuarios;

namespace SGE.Infraestructura;

public class ConversorService : IConversorService
{
    public string Convertir(string contraseña)
    {
        byte[] bytesOriginales = Encoding.UTF8.GetBytes(contraseña);

        byte[] hashBytes = SHA256.HashData(bytesOriginales);

        return Convert.ToHexString(hashBytes).ToLower();
    }
}