using System;
using System.Collections.Generic;
using System.Linq;
using Microservice.WorkItems.Models;

namespace Microservice.WorkItems.Services
{
    public class WorkItemService
    {
        // Lista en memoria para simular nuestra base de datos de Ítems de Trabajo
        private static readonly List<WorkItem> _workItemDatabase = new List<WorkItem>();

        public WorkItem AsignarYCrearItem(string titulo, DateTime fechaEntrega, RelevanciaItem relevancia, List<UsuarioDto> usuarios)
        {
            // 1. Filtrar los usuarios que NO estén saturados (Saturado = más de 3 de alta relevancia)
            var usuariosDisponibles = usuarios
                .Where(u => u.ItemsAltaRelevanciaCount <= 3)
                .ToList();

            if (!usuariosDisponibles.Any())
            {
                throw new Exception("Todos los usuarios del sistema están saturados.");
            }

            UsuarioDto usuarioElegido = null;
            int diasRestantes = (fechaEntrega.Date - DateTime.Today).Days;
            bool esUrgente = diasRestantes < 3;
            bool esAltaRelevancia = relevancia == RelevanciaItem.Alta;

            // 2. Aplicar el algoritmo estricto de CONFIAMED
            if (esUrgente)
            {
                // Urgente (< 3 días): Al que tenga MENOS ítems pendientes totales
                usuarioElegido = usuariosDisponibles
                    .OrderBy(u => u.ItemsPendientesCount)
                    .First();
            }
            else if (esAltaRelevancia)
            {
                // Alta relevancia con tiempo: Al que tenga menos pendientes de alta relevancia, luego menos totales
                usuarioElegido = usuariosDisponibles
                    .OrderBy(u => u.ItemsAltaRelevanciaCount)
                    .ThenBy(u => u.ItemsPendientesCount)
                    .First();
            }
            else
            {
                // Baja relevancia con tiempo: Distribución normal por menos ítems totales
                usuarioElegido = usuariosDisponibles
                    .OrderBy(u => u.ItemsPendientesCount)
                    .First();
            }

            // 3. Modificar los contadores del objeto real en la lista estática
            usuarioElegido.ItemsPendientesCount++;
            if (esAltaRelevancia)
            {
                usuarioElegido.ItemsAltaRelevanciaCount++;
            }

            // 4. Crear y retornar el nuevo WorkItem con el usuario asignado
            var nuevoItem = new WorkItem
            {
                Id = Guid.NewGuid(),
                Titulo = titulo,
                FechaEntrega = fechaEntrega,
                Relevancia = relevancia,
                Estado = EstadoItem.Pendiente,
                AsignedUsername = usuarioElegido.Username
            };

            // 🌟 SE CORRIGE AQUÍ: Guardamos activamente el ítem en la lista para el GET
            _workItemDatabase.Add(nuevoItem);

            return nuevoItem;
        }

        // Método auxiliar para listar todos los ítems y validar resultados
        public List<WorkItem> ObtenerTodosLosItems()
        {
            return _workItemDatabase;
        }
    }
}