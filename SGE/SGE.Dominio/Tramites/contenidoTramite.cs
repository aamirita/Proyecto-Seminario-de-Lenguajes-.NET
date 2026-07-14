using SGE.Dominio.Comun;

namespace SGE.Dominio.Tramites;

public record class ContenidoTramite
{
    public string Contenido {get; private init;} = null!;

    public ContenidoTramite(string C)
    {
        if (string.IsNullOrWhiteSpace(C))
        {
            throw new DominioException("El contenido de un tramite no puede estar vacío.");
        }

        Contenido = C;
    }

    protected ContenidoTramite() { }

    public override string ToString() => Contenido;
}