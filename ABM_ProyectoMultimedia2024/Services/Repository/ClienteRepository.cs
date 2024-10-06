using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Services.Repository
{
    public class ClienteRepository : ICliente
    {
        private readonly SuperCineContext _context;

        public ClienteRepository(SuperCineContext context)
        {
            _context = context;
        }

        public async Task<bool> createCliente(Cliente c)
        {
            _context.Add(c);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> DeleteClienteAsync(int id)
        {
            var Cliente = await _context.Cliente.FindAsync(id);
            if (Cliente != null)
            {
                var ClientePedido = _context.Pedido
                .Where(pd => pd.IdCliente == id);

            
                _context.Pedido.RemoveRange(ClientePedido);
                _context.Cliente.Remove(Cliente);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<Cliente>> GetClienteAsync()
        {
            var a = await _context.Cliente.ToListAsync();
            return a;
        }

        public async Task<Cliente> GetClienteDetallsAsync(int id)
        {
            var cliente = await _context.Cliente
                .FirstOrDefaultAsync(m => m.IdCliente == id);
            return cliente;
        }

        public async Task<bool> updateCliente(Cliente Cliente)
        {
            try
            {
                _context.Cliente.Update(Cliente);
                await _context.SaveChangesAsync();
                return true;  // Retorna true si la actualización es exitosa.
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;  // Retorna false en caso de error, como conflictos de concurrencia.
            }
        }
        public async Task<bool> ClienteExistsAsync(int id)
        {
            return await _context.Cliente.AnyAsync(e => e.IdCliente == id);
        }
    }
}
