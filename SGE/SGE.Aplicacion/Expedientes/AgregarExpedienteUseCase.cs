namespace SGE.Aplicacion.Expedientes;
using SGE.Aplicacion.Autorizacion;
using SGE.Aplicacion.Comun;
using SGE.Dominio;
using SGE.Dominio.Expedientes;
using SGE.Dominio.Usuarios;

public class AgregarExpedienteUseCase (IExpedienteRepository repositorio, IAutorizacionService autorizacion, ITimeProvider tiempo, IUnidadDeTrabajo uow)
{
    public AgregarExpedienteResponse Ejecutar (AgregarExpedienteRequest request, Guid IdUsuario)
    {
        if (!autorizacion.PoseeElPermiso(IdUsuario, Permiso.ExpedienteAlta))
        {
            throw new AutorizacionException("El usuario no puede realizar esa acción.");
        }

        Caratula caratula = new Caratula (request.Caratula);
        Expediente expediente = new Expediente(caratula, tiempo.Obtener(), IdUsuario);

        repositorio.Agregar(expediente);

        uow.Guardar();

        return new AgregarExpedienteResponse(expediente.Id);
    }
}