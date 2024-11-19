using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Services.Repository
{
    public class PedidoRepository : IPedido
    {
        private readonly SuperCineContext _context;

        public PedidoRepository(SuperCineContext context)
        {
            _context = context;
        }

        public async Task<bool> createPedido(Pedido pedido)
        {
            _context.Pedido.Add(pedido);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> createDetallesPedido(List<DetallePedido> detalles)
        {
            _context.DetallePedido.AddRange(detalles);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePedidoAsync(int id)
        {
            var Pedido = await _context.Pedido.FindAsync(id);
            if (Pedido != null)
            {
                var PedidoPelicula = _context.DetallePedido
                .Where(pd => pd.IdPedido== id);

                _context.DetallePedido.RemoveRange(PedidoPelicula);



                _context.Pedido.Remove(Pedido);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<Pedido>> GetPedidoAsync()
        {
            var superCineContext = await _context.Pedido.
                Include(p => p.IdClienteNavigation).ToListAsync();
            return superCineContext;
        }

        public async Task<Pedido> GetPedidoDetallsAsync(int id)
        {
            var pedido = await _context.Pedido
                .Include(p => p.IdClienteNavigation)
                .FirstOrDefaultAsync(m => m.IdPedido == id);
            return pedido;
        }

        public async Task<Pedido> updatePedido(Pedido Pedido)
        {
            
                _context.Pedido.Update(Pedido);
                await _context.SaveChangesAsync();
                return Pedido;  // Retorna true si la actualización es exitosa.
           
            
        }
        public async Task<List<Cliente>> GetClientesAsync()
        {
            return await _context.Cliente.ToListAsync();
        }

        public async Task<bool> PedidoExistsAsync(int id)
        {
            return await _context.Pedido.AnyAsync(e => e.IdPedido == id);
        }

    }
}
