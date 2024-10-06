using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Services.Repository
{
    public class DetalleGeneroRepository : IDetalleGenero
    {
        private readonly SuperCineContext _context;

        public DetalleGeneroRepository(SuperCineContext context)
        {
            _context = context;
        }

        public async Task<bool> createDetalleGenero(DetalleGenero D)
        {
            _context.Add(D);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDetalleGeneroAsync(int id)
        {
            var detalleGenero = await _context.DetalleGenero.FindAsync(id);
            if (detalleGenero != null)
            {

                _context.DetalleGenero.Remove(detalleGenero);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<DetalleGenero>> GetDetalleGeneroAsync()
        {
            var superCineContext = await _context.DetalleGenero.
                Include(d => d.IdGeneroNavigation).
                Include(d => d.IdPeliculaNavigation).ToListAsync();
            return superCineContext;
        }

        public async Task<DetalleGenero> GetDetalleGeneroDetallsAsync(int id)
        {
            var detalleGenero = await _context.DetalleGenero
               .Include(d => d.IdGeneroNavigation)
               .Include(d => d.IdPeliculaNavigation)
               .FirstOrDefaultAsync(m => m.IdDetalleGenero == id);
            return detalleGenero;
        }

        public async Task<bool> updateDetalleGenero(DetalleGenero DetalleGenero)
        {
            try
            {
                _context.DetalleGenero.Update(DetalleGenero);
                await _context.SaveChangesAsync();
                return true;  // Retorna true si la actualización es exitosa.
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;  // Retorna false en caso de error, como conflictos de concurrencia.
            }
        }
        public async Task<List<Genero>> GetGenerosAsync()
        {
            return await _context.Genero.ToListAsync();
        }

        public async Task<List<Pelicula>> GetPeliculasAsync()
        {
            return await _context.Pelicula.ToListAsync();
        }
        public async Task<bool> DetalleGeneroExistsAsync(int id)
        {
            return await _context.DetalleGenero.AnyAsync(e => e.IdDetalleGenero == id);
        }
    }
}
