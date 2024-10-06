using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Services.Repository
{
    public class GeneroRepository : IGenero
    {
        private readonly SuperCineContext _context;

        public GeneroRepository(SuperCineContext context)
        {
            _context = context;
        }

        public async Task<bool> createGenero(Genero G)
        {
            _context.Add(G);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteGeneroAsync(int id)
        {
            var genero = await _context.Genero.FindAsync(id);
            if (genero != null)
            {
                var peliculagenero = _context.DetalleGenero
                .Where(pd => pd.IdGenero == id);

                _context.DetalleGenero.RemoveRange(peliculagenero);


                _context.Genero.Remove(genero);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<Genero>> GetGeneroAsync()
        {
            var SuperCineContext = await _context.Genero.
                Include(g => g.DetalleGenero).
                ThenInclude(Dg => Dg.IdPeliculaNavigation).ToListAsync();
            return SuperCineContext;
        }

        public async Task<Genero> GetGeneroDetallsAsync(int id)
        {
            var genero = await _context.Genero
               .FirstOrDefaultAsync(m => m.IdGenero == id);
            return genero;
        }

        public async Task<bool> updateGenero(Genero Genero)
        {
            try
            {
                _context.Genero.Update(Genero);
                await _context.SaveChangesAsync();
                return true;  // Retorna true si la actualización es exitosa.
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;  // Retorna false en caso de error, como conflictos de concurrencia.
            }
        }
        public async Task<bool> GeneroExistsAsync(int id)
        {
            return await _context.Genero.AnyAsync(e => e.IdGenero == id);
        }
    }
}
