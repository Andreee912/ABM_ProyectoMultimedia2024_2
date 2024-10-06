using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Services.Repository
{
    public class DetalleActorRepository : IDetalleActor
    {
        private readonly SuperCineContext _context;

        public DetalleActorRepository(SuperCineContext context)
        {
            _context = context;
        }

        public async Task<bool> createDetalleActor(DetalleActor D)
        {
            _context.Add(D);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDetalleActorAsync(int id)
        {
            var detalleActor = await _context.DetalleActor.FindAsync(id);
            if (detalleActor != null)
            {
                
                _context.DetalleActor.Remove(detalleActor);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<DetalleActor>> GetDetalleActorAsync()
        {
            var superCineContext = await _context.DetalleActor.
                Include(d => d.IdActorNavigation).
                Include(d => d.IdPeliculaNavigation).ToListAsync();
            return superCineContext;
        }

        public async Task<DetalleActor> GetDetalleActorDetallsAsync(int id)
        {
            var detalleActor = await _context.DetalleActor
                .Include(d => d.IdActorNavigation)
                .Include(d => d.IdPeliculaNavigation)
                .FirstOrDefaultAsync(m => m.IdDetalleActor == id);
            return detalleActor;
        }

        public async Task<bool> updateDetalleActor(DetalleActor DetalleActor)
        {
            try
            {
                _context.DetalleActor.Update(DetalleActor);
                await _context.SaveChangesAsync();
                return true;  // Retorna true si la actualización es exitosa.
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;  // Retorna false en caso de error, como conflictos de concurrencia.
            }
        }
        public  Task<List<Actor>> GetActoresAsync()
        {
            return  _context.Actor.ToListAsync();
        }

        public Task<List<Pelicula>> GetPeliculasAsync()
        {
            return  _context.Pelicula.ToListAsync();
        }
        public async Task<bool> DetalleActorExistsAsync(int id)
        {
            return await _context.DetalleActor.AnyAsync(e => e.IdDetalleActor == id);
        }
    }
}
