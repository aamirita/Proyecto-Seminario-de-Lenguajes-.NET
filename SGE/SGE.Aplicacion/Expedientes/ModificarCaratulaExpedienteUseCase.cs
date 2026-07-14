namespace SGE.Aplicacion.Expedientes;
using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Dominio;
using SGE.Dominio.Expedientes;
using SGE.Dominio.Usuarios;

public class ModificarCaratulaExpedienteUseCase(IExpedienteRepository repositorio, IAutorizacionService autorizacion, ITimeProvider tiempo, IUnidadDeTrabajo uow)
{
    public ModificarCaratulaExpedienteResponse Ejecutar (ModificarCaratulaExpedienteRequest request, Guid IdUsuario)
    {
        if(!autorizacion.PoseeElPermiso(IdUsuario, Permiso.ExpedienteModificacion))
        {
            throw new AutorizacionException("El usuario no puede realizar esa acción");
        }

        Expediente? expediente = repositorio.ObtenerPorID(request.Id);

        if (expediente == null)
        {
            throw new EntidadNoEncontradaException("No se encontró la entidad que desea modificar.");
        }

        Caratula caratula = new Caratula(request.Caratula);
        
        expediente.ModificarCaratula(caratula, IdUsuario, tiempo.Obtener());

        uow.Guardar();

        return new ModificarCaratulaExpedienteResponse (expediente.Id);
    }
}