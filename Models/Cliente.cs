using Restaurante.Models;
using System.ComponentModel.DataAnnotations;

namespace Restaurante.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [Phone]
        public string Telefono { get; set; }

        public List<Pedido> Pedidos { get; set; }
    }
}