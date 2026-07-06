using Microsoft.AspNetCore.Mvc;
using Microservice.Usuarios.Models;
using System.Collections.Generic;
using System.Linq;

namespace Microservice.Usuarios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        // "Base de datos" en memoria compartida para los usuarios
        private static readonly List<Usuario> _usuarios = new List<Usuario>
        {
            // Inicializamos con el caso de prueba del Documento: Usuario A y B
            new Usuario { Username = "UsuarioA", ItemsPendientesCount = 1, ItemsCompletadosCount = 0, ItemsAltaRelevanciaCount = 0 },
            new Usuario { Username = "UsuarioB", ItemsPendientesCount = 3, ItemsCompletadosCount = 0, ItemsAltaRelevanciaCount = 2 }
        };

        [HttpGet]
        public ActionResult<List<Usuario>> GetUsuarios()
        {
            return Ok(_usuarios);
        }

        [HttpPost("actualizar-contadores")]
        public IActionResult ActualizarContadores([FromQuery] string username, [FromQuery] bool esAltaRelevancia)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Username == username);
            if (usuario == null) return NotFound("Usuario no encontrado.");

            usuario.ItemsPendientesCount++;
            if (esAltaRelevancia)
            {
                usuario.ItemsAltaRelevanciaCount++;
            }

            return Ok(usuario);
        }
    }
}