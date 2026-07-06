using Microsoft.AspNetCore.Mvc;
using Microservice.WorkItems.Models;
using Microservice.WorkItems.Services;
using System;
using System.Collections.Generic;

namespace Microservice.WorkItems.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkItemsController : ControllerBase
    {
        private readonly WorkItemService _workItemService;

        // 🌟 SOLUCIÓN: Hacemos la lista estática y global dentro del controlador
        // para que guarde los cambios entre cada ejecución de Swagger
        private static readonly List<UsuarioDto> _usuariosDelSistema = new List<UsuarioDto>
        {
            new UsuarioDto { Username = "UsuarioA", ItemsPendientesCount = 3, ItemsCompletadosCount = 0, ItemsAltaRelevanciaCount = 2 },
            new UsuarioDto { Username = "UsuarioB", ItemsPendientesCount = 1, ItemsCompletadosCount = 0, ItemsAltaRelevanciaCount = 0 }
        };

        public WorkItemsController(WorkItemService workItemService)
        {
            _workItemService = workItemService;
        }

        [HttpGet]
        public ActionResult<List<WorkItem>> GetItems()
        {
            return Ok(_workItemService.ObtenerTodosLosItems());
        }

        [HttpPost("asignar")]
        public ActionResult<WorkItem> AsignarTarea([FromQuery] string titulo, [FromQuery] DateTime fechaEntrega, [FromQuery] RelevanciaItem relevancia)
        {
            try
            {
                // 🌟 Pasamos la lista estática global al servicio
                var itemAsignado = _workItemService.AsignarYCrearItem(titulo, fechaEntrega, relevancia, _usuariosDelSistema);

                // NOTA: Asegúrate de que dentro de tu '_workItemService.AsignarYCrearItem' 
                // estés sumando +1 a los contadores del usuario elegido en la lista recibida,
                // por ejemplo: usuarioElegido.ItemsPendientesCount++;

                return Ok(itemAsignado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}