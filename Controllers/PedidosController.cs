using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurante.Data;
using Restaurante.DTOs;
using Restaurante.Models;

namespace RestaurantAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PedidosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var pedidos = await _context.Pedidos.Include(p => p.Cliente).ToListAsync();
            return Ok(pedidos);
        }

        [HttpPost]
        public async Task<IActionResult> Post(PedidoDTO dto)
        {
            var pedido = new Pedido
            {
                Descripcion = dto.Descripcion,
                Estado = dto.Estado,
                ClienteId = dto.ClienteId
            };

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return Ok(pedido);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, PedidoDTO dto)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null) return NotFound();

            pedido.Descripcion = dto.Descripcion;
            pedido.Estado = dto.Estado;
            pedido.ClienteId = dto.ClienteId;

            await _context.SaveChangesAsync();
            return Ok(pedido);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null) return NotFound();

            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}