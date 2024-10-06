using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Services.Repository
{
    public class DetalleDirectorRepository : IDetalleDirector
    {
        private readonly SuperCineContext _context;

        public DetalleDirectorRepository(SuperCineContext context)
        {
            _context = context;
        }

        public async Task<bool> createDetalleDirector(DetalleDirector D)
        {
            _context.Add(D);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDetalleDirectorAsync(int id)
        {
            var detalleDirector = await _context.DetalleDirector.FindAsync(id);
            if (detalleDirector != null)
            {

                _context.DetalleDirector.Remove(detalleDirector);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<DetalleDirector>> GetDetalleDirectorAsync()
        {
            var superCineContext = await _context.DetalleDirector.
                Include(d => d.IdDirectorNavigation).
                Include(d => d.IdPeliculaNavigation).ToListAsync();
            return superCineContext;
        }

        public async Task<DetalleDirector> GetDetalleDirectorDetallsAsync(int id)
        {
            var detalleDirector = await _context.DetalleDirector
                .Include(d => d.IdDirectorNavigation)
                .Include(d => d.IdPeliculaNavigation)
                .FirstOrDefaultAsync(m => m.IdDetalleDirector == id);
            return detalleDirector;
        }

        public async Task<bool> updateDetalleDirector(DetalleDirector DetalleDirector)
        {
            try
            {
                _context.DetalleDirector.Update(DetalleDirector);
                await _context.SaveChangesAsync();
                return true;  // Retorna true si la actualización es exitosa.
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;  // Retorna false en caso de error, como conflictos de concurrencia.
            }
        }
        public async Task<List<Director>> GetDirectoresAsync()
        {
            return await _context.Director.ToListAsync();
        }

        public async Task<List<Pelicula>> GetPeliculasAsync()
        {
            return await _context.Pelicula.ToListAsync();
        }
        public async Task<bool> DetalleDirectorExistsAsync(int id)
        {
            return await _context.DetalleDirector.AnyAsync(e => e.IdDetalleDirector == id);
        }
    }
}
