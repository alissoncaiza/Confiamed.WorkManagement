namespace Microservice.WorkItems.Models
{
    public class UsuarioDto
    {
        public string Username { get; set; }
        public int ItemsPendientesCount { get; set; }
        public int ItemsCompletadosCount { get; set; }
        public int ItemsAltaRelevanciaCount { get; set; }
    }
}
