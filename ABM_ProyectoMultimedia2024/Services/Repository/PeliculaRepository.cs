using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Services.Repository
{
    public class PeliculaRepository : IPelicula
    {
        private readonly SuperCineContext _context;

        public PeliculaRepository(SuperCineContext context)
        {
            _context = context;
        }
       

        public async Task<bool> createPelicula(Pelicula p)
        {
            _context.Pelicula.Add(p);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePeliculaAsync(int id)
        {
            var pelicula = await _context.Pelicula.FindAsync(id);
            if (pelicula != null)
            {
                var peliculaDirectores = _context.DetalleDirector
                .Where(pd => pd.IdPelicula == id);

                _context.DetalleDirector.RemoveRange(peliculaDirectores);

                var peliculaActores = _context.DetalleActor
                .Where(pd => pd.IdPelicula == id);

                _context.DetalleActor.RemoveRange(peliculaActores);

                var peliculaGenero = _context.DetalleGenero
                .Where(pd => pd.IdPelicula == id);

                _context.DetalleGenero.RemoveRange(peliculaGenero);


                _context.Pelicula.Remove(pelicula);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<Pelicula>> GetPeliculaAsync()
        {
            var SuperCinetContex = await _context.Pelicula.
              Include(De => De.DetalleDirector).
              ThenInclude(D => D.IdDirectorNavigation).ToListAsync();


            return SuperCinetContex;
        }

        public async Task<Pelicula> GetPeliculaDetallsAsync(int id)
        {
            var pelicula = await _context.Pelicula
                .FirstOrDefaultAsync(m => m.IdPelicula == id);
            return pelicula;
        }

        public async Task<bool> updatePelicula(Pelicula pelicula)
        {
            try
            {
                _context.Pelicula.Update(pelicula);
                await _context.SaveChangesAsync();
                return true;  // Retorna true si la actualización es exitosa.
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;  // Retorna false en caso de error, como conflictos de concurrencia.
            }
        }
        public async Task<bool> PeliculaExistsAsync(int id)
        {
            return await _context.Pelicula.AnyAsync(e => e.IdPelicula == id);
        }
    }
}
