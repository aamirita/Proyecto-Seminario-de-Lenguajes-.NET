using SGE.Aplicacion.Comun;

namespace SGE.Infraestructura;

public class ProveedorTiempo : ITimeProvider
{
    public DateTime Obtener()
    {
        return DateTime.Now;
    }
}