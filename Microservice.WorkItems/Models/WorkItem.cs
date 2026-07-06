using System;

namespace Microservice.WorkItems.Models
{
    public class WorkItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Titulo { get; set; }
        public DateTime FechaEntrega { get; set; }
        public RelevanciaItem Relevancia { get; set; }
        public EstadoItem Estado { get; set; } = EstadoItem.Pendiente;

        // Almacena el Username del usuario asignado
        public string AsignedUsername { get; set; }
    }
}