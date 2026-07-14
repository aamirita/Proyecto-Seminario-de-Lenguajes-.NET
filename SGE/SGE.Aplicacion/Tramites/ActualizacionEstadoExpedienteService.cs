using SGE.Aplicacion.Comun;
using SGE.Aplicacion.Expedientes;
using SGE.Dominio.Expedientes;
using SGE.Dominio.Tramites;

namespace SGE.Aplicacion.Tramites;

public class ActualizacionEstadoExpedienteService(ITramiteRepository repositorioT, IExpedienteRepository repositorioE, ITimeProvider tiempo)
{
    public bool Ejecutar(Guid IdExpediente, Guid IdUsuario)
    {
        IEnumerable<Tramite> tramites = repositorioT.ObtenerPorExpedienteID(IdExpediente);
        Expediente? expediente = repositorioE.ObtenerPorID(IdExpediente);

        if(expediente == null)
        {
            throw new EntidadNoEncontradaException("La entidad no encontrada.");
        }

        if (!tramites.Any())
        {
            return expediente.ActualizarEstado(null, IdUsuario, tiempo.Obtener());
        }
        else
        {
            Tramite max = tramites.OrderByDescending(t => t.FechaCreacion).First();

            return expediente.ActualizarEstado(max.Etiqueta, IdUsuario, tiempo.Obtener());
        }

    }
}