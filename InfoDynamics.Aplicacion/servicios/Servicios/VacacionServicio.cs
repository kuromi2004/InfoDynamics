using InfoDynamics.Aplicacion.CustomException;
using InfoDynamics.Aplicacion.dtos;
using InfoDynamics.Aplicacion.servicios.IServicios.IServicioMapping;
using InfoDynamics.Dominio.Entidades;
using InfoDynamics.Dominio.interfaces;

namespace InfoDynamics.Aplicacion.servicios.Servicios
{


    public class VacacionAprobacionService
: IVacacionAprobacionService
    {
        private readonly IGenericRepository<Vacacion> _vacacionRepo;

        private readonly IGenericRepository<Usuario> _usuarioRepo;

        private readonly IUnitOfWork _unitOfWork;

        public VacacionAprobacionService(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            _vacacionRepo =
                _unitOfWork.Repository<Vacacion>();

            _usuarioRepo =
                _unitOfWork.Repository<Usuario>();
        }

        // EMPLEADO CREA SOLICITUD
        public async Task<Vacacion> SolicitarVacacionAsync(
            VacacionDto.VacacionCreateDTO dto)
        {
            if (dto.FechaInicio.Date < DateTime.UtcNow.Date)
            {
                throw new ValidationException(
                    "La fecha final no puede ser menor a la inicial.");
            }

            var usuario =
                await _usuarioRepo.GetByIdAsync(
                    dto.SolicitanteId);

            if (usuario == null)
            {
                throw new EntityNotFoundException(
                    $"No existe el usuario con ID {dto.SolicitanteId}.");
            }

            var vacacion = new Vacacion
            {
                fecha_inicio = dto.FechaInicio,

                fecha_fin = dto.FechaFin,

                fecha_solicito = DateTime.UtcNow,

                estado = "Pendiente",

                no_usuario = dto.SolicitanteId,

                RowVersion =
                    Guid.NewGuid().ToByteArray()
            };

            try
            {
                await _vacacionRepo.AddAsync(
                    vacacion);

                await _unitOfWork.SaveChangesAsync();

                return vacacion;
            }

            catch (Exception ex)
            {
                throw new Exception(
                    "Ocurrió un error al registrar la solicitud de vacaciones.",
                    ex);
            }
        }

        // ADMIN APRUEBA O RECHAZA
        public async Task EvaluarVacacionAsync(
            VacacionDto.VacacionAprobacionDTO dto)
        {
            var vacacion =
                await _vacacionRepo.GetByIdAsync(
                    dto.VacacionId);

            if (vacacion == null)
            {
                throw new EntityNotFoundException(
                    $"No existe la solicitud con ID {dto.VacacionId}.");
            }

            if (vacacion.estado != "Pendiente")
            {
                throw new ConflictException(
                    "La solicitud ya fue evaluada.");
            }

            var administrador =
                await _usuarioRepo.GetByIdAsync(
                    dto.AprobadorId);

            if (administrador == null)
            {
                throw new EntityNotFoundException(
                    $"No existe el administrador con ID {dto.AprobadorId}.");
            }

            vacacion.estado =
                dto.EstadoDecision;

            vacacion.id_administrador =
                dto.AprobadorId;

            vacacion.fecha_aprobo =
                DateTime.UtcNow;

            try
            {
                await _vacacionRepo.UpdateAsync(
                    vacacion);

                await _unitOfWork.SaveChangesAsync();
            }

            catch (Exception ex)
            {
                throw new Exception(
                    "Ocurrió un error al evaluar la solicitud.",
                    ex);
            }
        }
    }
}