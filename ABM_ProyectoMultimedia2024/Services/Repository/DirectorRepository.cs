using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace ABM_ProyectoMultimedia2024.Services.Repository
{
    public class DirectorRepository : IDirector
    {
        private readonly SuperCineContext _context;

        public DirectorRepository(SuperCineContext context)
        {
            _context = context;
        }

        public async Task<bool> createDirector(Director D)
        {
            _context.Director.Add(D);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteDirectorAsync(int id)
        {
            var director = await _context.Director.FindAsync(id);
            if (director != null)
            {
                var peliculaDirectores = _context.DetalleDirector
                .Where(pd => pd.IdDirector == id);

                _context.DetalleDirector.RemoveRange(peliculaDirectores);


                _context.Director.Remove(director);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<Director>> GetDirectorAsync()
        {
            var SuperCineContext = await _context.Director.
               Include(De => De.DetalleDirector).
               ThenInclude(P => P.IdPeliculaNavigation).ToListAsync();

            return SuperCineContext;
        }

        public async Task<Director> GetDirectorDetallsAsync(int id)
        {
            var director = await _context.Director
               .FirstOrDefaultAsync(m => m.IdDirector == id);
            return director;
        }

        public async Task<bool> updateDirector(Director Director)
        {
            try
            {
                _context.Director.Update(Director);
                await _context.SaveChangesAsync();
                return true;  // Retorna true si la actualización es exitosa.
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;  // Retorna false en caso de error, como conflictos de concurrencia.
            }
        }
        public async Task<bool> DirectorExistsAsync(int id)
        {
            return await _context.Director.AnyAsync(e => e.IdDirector == id);
        }
    }
}
