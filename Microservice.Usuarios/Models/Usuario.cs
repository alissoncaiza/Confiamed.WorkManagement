namespace Microservice.Usuarios.Models
{
    public class Usuario
    {
        public string Username { get; set; }
        public int ItemsPendientesCount { get; set; }
        public int ItemsCompletadosCount { get; set; }
        public int ItemsAltaRelevanciaCount { get; set; }
    }
}
