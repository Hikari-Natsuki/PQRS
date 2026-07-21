using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PQRSUsuario.Developer.Data;

namespace PQRSUsuario.Developer.Controller
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("por-correo/{correo}")]
        public async Task<IActionResult> ObtenerPorCorreo([FromRoute] string correo)
        {
            var usuario = await _context.FuncionarioResponsableDB
                .Where(u => u.CorreoElectronico.ToLower() == correo.ToLower())
                .Select(u => new
                {
                    usuarioId = u.UsuarioId,
                    nombreCompleto = u.NombreCompleto,
                    correoElectronico = u.CorreoElectronico,
                    rolId = u.RolId,
                    ciudadId = u.CiudadId
                })
                .FirstOrDefaultAsync();

            return usuario is null
                ? NotFound(new { message = "No se encontró un usuario con ese correo electrónico." })
                : Ok(usuario);
        }
    }
}
