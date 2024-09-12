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
    }
}
