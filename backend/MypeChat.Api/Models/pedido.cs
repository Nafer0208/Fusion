namespace MypeChat.Api.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string Estado { get; set; } = "Pendiente";
        public decimal Total { get; set; }

        public Cliente? Cliente { get; set; }
    }
}
