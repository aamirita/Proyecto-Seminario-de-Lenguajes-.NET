namespace SGE.Aplicacion.Expedientes;

using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Dominio;
using SGE.Dominio.Comun;
using SGE.Dominio.Expedientes;
using SGE.Dominio.Usuarios;

public class CambiarEstadoExpedienteUseCase(IExpedienteRepository repositorio, IAutorizacionService autorizacion, ITimeProvider tiempo, IUnidadDeTrabajo uow)
{
    public CambiarEstadoExpedienteResponse Ejecutar(CambiarEstadoExpedienteRequest request, Guid IdUsuario)
    {
        if (!autorizacion.PoseeElPermiso(IdUsuario, Permiso.ExpedienteModificacion))
        {
            throw new AutorizacionException("El usuario no puede realizar esa acción.");
        }

        Expediente? expediente = repositorio.ObtenerPorID(request.Id);

        if (expediente == null)
        {
            throw new EntidadNoEncontradaException("La entidad que desea modificar no existe.");
        }

        if(!Enum.IsDefined(typeof(Estado), request.Estado))
        {
            throw new DominioException("El estado ingresado no corresponde al de un expediente válido");
        }

        expediente.CambiarEstado(Enum.Parse<Estado>(request.Estado), IdUsuario, tiempo.Obtener());

        uow.Guardar();

        return new CambiarEstadoExpedienteResponse(expediente.Id);
    }
}