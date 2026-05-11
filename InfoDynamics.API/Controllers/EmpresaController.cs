
using InfoDynamics.Aplicacion.CustomException;
using InfoDynamics.Aplicacion.dtos;
using InfoDynamics.Aplicacion.servicio;
using InfoDynamics.Aplicacion.servicio.IServicios;
using InfoDynamics.Aplicacion.servicios.Servicios;
using Microsoft.AspNetCore.Mvc;


namespace InfoDynamics.API.Controllers


{
    [ApiController]
    [Route("api/[controller]")]



    public class EmpresaController : ControllerBase
    {
        private readonly IReadServiceAsync<EmpresaDto> _readService;
        private readonly IWriteServiceAsync<EmpresaDto> _writeService;
        private readonly EmpresaService _empresaService;

        public EmpresaController(
            IReadServiceAsync<EmpresaDto> readService,

            IWriteServiceAsync<EmpresaDto> writeService,

            EmpresaService empresaService)
        {
            _readService = readService;

            _writeService = writeService;

            _empresaService = empresaService;
        }

        [HttpGet]
      
       
        public async Task<ActionResult<IEnumerable<EmpresaDto>>> GetAll()
        {

            try
            {
                var empresas = await _readService.GetAllAsync();
                return Ok(empresas);
            }
            catch (EntityNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmpresaDto>> GetById(int id)
        {
            try
            {
                var empresa = await _readService.GetByIdAsync(id);
                return Ok(empresa);
            }
            catch (EntityNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        
        [HttpPost]

       
        public async Task<ActionResult> Create(
            [FromBody] EmpresaDto dto)
        {
           
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var empresaCreada =
                    await _empresaService
                        .CreateFromDtoAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new
                    {
                        id = empresaCreada.id_empresa
                    },
                    empresaCreada);
            }

            catch (ValidationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }

            catch (ConflictException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }

            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message =
                        "Ocurrió un error interno del servidor."
                });
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] EmpresaDto dto)
        {
            if (id != dto.IDEmpresa)
                return BadRequest(new { message = "El ID de la ruta no coincide con el del objeto." });

            await _writeService.UpdateAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _writeService.DeleteAsync(id);
            return NoContent();
        }
    }
}