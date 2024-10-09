using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Services.Repository
{
    public class DetallePedidoRepository : IDetallePedidos
    {
        private readonly SuperCineContext _context;

        public DetallePedidoRepository(SuperCineContext context)
        {
            _context = context;
        }

        public async Task<bool> createDetallePedido(DetallePedido d)
        {
            _context.Add(d);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDetallePedidoAsync(int id)
        {
            var detallePedido = await _context.DetallePedido.FindAsync(id);
            if (detallePedido != null)
            {

                _context.DetallePedido.Remove(detallePedido);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<DetallePedido>> GetDetallePedidoAsync()
        {
            var superCineContext = await _context.DetallePedido.
               Include(d => d.IdPedidoNavigation).
               Include(d => d.IdPeliculaNavigation).ToListAsync();
            return superCineContext;
        }

        public async Task<DetallePedido> GetDetallePedidoDetallsAsync(int id)
        {
            var detallePedido = await _context.DetallePedido
                .Include(d => d.IdPedidoNavigation)
                .Include(d => d.IdPeliculaNavigation)
                .FirstOrDefaultAsync(m => m.IdDetallePedido == id);
            return detallePedido;

        }

        public async Task<bool> updateDetallePedido(DetallePedido DetallePedido)
        {
            try
            {
                _context.DetallePedido.Update(DetallePedido);
                await _context.SaveChangesAsync();
                return true;  // Retorna true si la actualización es exitosa.
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;  // Retorna false en caso de error, como conflictos de concurrencia.
            }
        }
        public async Task<List<Pedido>> GetPedidosAsync()
        {
            return await _context.Pedido.ToListAsync();
        }

        public async Task<List<Pelicula>> GetPeliculasAsync()
        {
            return await _context.Pelicula.ToListAsync();
        }
        public async Task<bool> DetallePedidoExistsAsync(int id)
        {
            return await _context.DetallePedido.AnyAsync(e => e.IdDetallePedido == id);
        }
    }
}
