using Restaurante.Models.Enums;
using Restaurante.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurante.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        [Required]
        public string Descripcion { get; set; }

        public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

        [ForeignKey("Cliente")]
        public int ClienteId { get; set; }

        public Cliente Cliente { get; set; }
    }
}