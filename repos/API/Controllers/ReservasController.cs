using API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.DTO;

namespace API.Controllers
{
    [Authorize(Roles = "Admin, Profesor")]
    [ApiController]
    [Route("api/[controller]")]
    public class ReservasController : ControllerBase
    {
        private readonly ReservaService _service;

        public ReservasController(ReservaService service)
        {
            _service = service;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ReservaLaboratorioDto>>> Listar()
            => Ok(await _service.ListarAsync());

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ReservaLaboratorioDto>> Obtener(int id)
        {
            var dto = await _service.ObtenerAsync(id);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<ReservaLaboratorioDto>> Crear([FromBody] ReservaLaboratorioDto dto)
        {
            if (dto == null)
                return BadRequest("La reserva es requerida");

            if (dto.FechaHoraFin <= dto.FechaHoraInicio)
                return BadRequest("La fecha de fin debe ser mayor a la de inicio");

            try
            {
                var creado = await _service.CrearAsync(dto);
                return CreatedAtAction(nameof(Obtener), new { id = creado.IdReserva }, creado);
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Ocurrio un error al crear la reserva" });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var eliminado = await _service.EliminarAsync(id);

                if (!eliminado)
                    return NotFound(new { mensaje = "La reserva no existe" });

                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Ocurrio un error al eliminar la reserva" });
            }
        }
    }
}
