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

        public Task<bool> createPelicula(Pelicula p)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Pelicula>> GetPeliculaAsync()
        {
            var SuperCinetContex = await _context.Pelicula.
              Include(De => De.DetalleDirector).
              ThenInclude(D => D.IdDirectorNavigation).ToListAsync();


            return SuperCinetContex;
        }

        public Task<Pelicula> GetPeliculaDetallsAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
