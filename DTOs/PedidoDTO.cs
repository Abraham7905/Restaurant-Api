using Restaurante.Models.Enums;

namespace Restaurante.DTOs
{
    public class PedidoDTO
    {
        public string Descripcion { get; set; }
        public EstadoPedido Estado { get; set; }
        public int ClienteId { get; set; }
    }
}