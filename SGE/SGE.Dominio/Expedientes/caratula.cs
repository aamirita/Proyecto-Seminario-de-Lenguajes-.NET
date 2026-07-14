using SGE.Dominio.Comun;

namespace SGE.Dominio.Expedientes;

public record class Caratula
{
    public string Contenido {get; private init;} = null!;

    public Caratula(string c)
    {
        if (string.IsNullOrWhiteSpace(c))
        {
            throw new DominioException("La caratula no puede estar vacía.");
        }

        Contenido = c;
    }

    protected Caratula() {}

    public override string ToString() => Contenido;
}