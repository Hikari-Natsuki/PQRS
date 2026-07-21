using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PQRSUsuario.Developer.DTO.PQRS;
using PQRSUsuario.Developer.Service;

namespace PQRSUsuario.Developer.Controller
{
    [ApiController]
    [Route("api/PQRS")]
    public class PQRSController : ControllerBase
    {
        private readonly PQRSService _pqrsService;

        public PQRSController(PQRSService pqrsService)
        {
            _pqrsService = pqrsService;
        }

        [HttpPost("RegistrarPQRS")]
        public async Task<IActionResult> RegistrarPQRS([FromBody] PQRSRegistroDTO pqrs)
        {
            try
            {
                var result = await _pqrsService.RegistrarPQRS(pqrs);
                return Ok(result);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Ocurrió un error al registrar la PQRS.",
                    details = $"Error: {ex.Message}"
                });
            }
        }

        // Consultar PQRS
        [HttpGet("ConsultarPQRS/{codigoRadicado}")]
        public async Task<IActionResult> ConsultarPQRS([FromRoute] string codigoRadicado)
        {
            try
            {
                var result = await _pqrsService.ConsultarPQRS(codigoRadicado);
                if (result == null)
                {
                    return NotFound(new { message = "No se encontró la PQRS con el código de radicado proporcionado." });
                }
                return Ok(result);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Ocurrió un error al consultar la PQRS.",
                    details = $"Error: {ex.Message}"
                });
            }
        }
        // Administrador
        [HttpGet("SinAsignar")]
        public async Task<IActionResult> ObtenerPQRSNoAsignadas()
        {
            try
            {
                var result = await _pqrsService.ObtenerSinAsignar();
                if (result.Count == 0)
                {
                    return NotFound(new { message = "No se encontraron PQRS sin asignar." });
                }
                return Ok(result);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Ocurrió un error al obtener las PQRS sin asignar.",
                    details = $"Error: {ex.Message}"
                });
            }
        }

        [HttpPost("AsignarPQRS/{pqrsId}")]
        public async Task<IActionResult> AsignarPQRS(
            [FromRoute] int pqrsId, 
            [FromBody] PQRSAsignarDTO pqrsAsig)
        {
            try
            {
                var result = await _pqrsService.AsignarPQRS(pqrsId, pqrsAsig);
                return Ok(result);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new 
                {
                    message = "Ocurrió un error al asignar la PQRS.",
                    details = $"Error: {ex.Message}"
                });
            }
        }

        // Empleado
        [HttpGet("ObtenerPQRSFuncionario/{funcionarioId}/{estado}")]
        public async Task<IActionResult> ObtenerPQRSFuncionario(
            [FromRoute] int funcionarioId,
            [FromRoute] string estado)
        {
            try
            {
                var resultado = await _pqrsService.ObtenerPQRSFuncionario(funcionarioId, estado);
                if(resultado.Count == 0)
                {
                    return NotFound(new { message = "No se encontraron PQRS para el funcionario." });
                }

                return Ok(resultado);
            }
            catch (ArgumentNullException ex)
            {  
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Ocurrió un error al obtener los PQRS del funcionario.",
                    details = $"Error: {ex.Message}"
                });
            }
        }

        [HttpGet("ObtenerPQRSFuncionario/{funcionarioId}")]
        public async Task<IActionResult> ObtenerTodasPQRSFuncionario([FromRoute] int funcionarioId)
        {
            try
            {
                var resultado = await _pqrsService.ObtenerPQRSFuncionario(funcionarioId, null);
                return Ok(resultado);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ocurrió un error al obtener las PQRS del funcionario.", details = ex.Message });
            }
        }

        // Solicitante
        [HttpGet("ObtenerPQRSSolicitante/{solicitanteId}")]
        public async Task<IActionResult> ObtenerPQRSSolicitante([FromRoute] int solicitanteId)
        {
            try
            {
                var resultado = await _pqrsService.ObtenerPQRSSolicitante(solicitanteId);
                return Ok(resultado);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ocurrió un error al obtener tus solicitudes.", details = ex.Message });
            }
        }

        [HttpPost("ResponderPQRS/{pqrsId}")]
        public async Task<IActionResult> ResponderPQRS(
            [FromBody] PQRSResponderDTO pqrsResponder, 
            [FromRoute]int pqrsId)
        {
            try
            {
                var result = await _pqrsService.ResponderDTO(pqrsId, pqrsResponder);
                return Ok(result);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Ocurrió un error al responder la PQRS.",
                    details = $"Error: {ex.Message}"
                });
            }
        }
    }
}
