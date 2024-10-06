using ABM_ProyectoMultimedia2024.Models.Contexts;
using ABM_ProyectoMultimedia2024.Models.Tables;
using ABM_ProyectoMultimedia2024.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Services.Repository
{
    public class ActorRepository : IActor
    {
        private readonly SuperCineContext _context;

        public ActorRepository(SuperCineContext context)
        {
            _context = context;
        }

        public async Task<bool> createActor(Actor A)
        {
            _context.Add(A);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteActorAsync(int id)
        {
            var actor = await _context.Actor.FindAsync(id);
            if (actor != null)
            {
                var peliculaActor = _context.DetalleActor
                .Where(pd => pd.IdActor == id);

                _context.DetalleActor.RemoveRange(peliculaActor);


                _context.Actor.Remove(actor);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<Actor>> GetActorAsync()
        {
            var SuperCineContext = await _context.Actor.
                Include(A => A.DetalleActor).
                ThenInclude(A => A.IdPeliculaNavigation).ToListAsync();
            return SuperCineContext;
        }

        public async Task<Actor> GetActorDetallsAsync(int id)
        {
            var actor = await _context.Actor
               .FirstOrDefaultAsync(m => m.IdActor == id);
            return actor;
        }

        public async Task<bool> updateActor(Actor Actor)
        {
            try
            {
                _context.Actor.Update(Actor);
                await _context.SaveChangesAsync();
                return true;  // Retorna true si la actualización es exitosa.
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;  // Retorna false en caso de error, como conflictos de concurrencia.
            }
        }
        public async Task<bool> ActorExistsAsync(int id)
        {
            return await _context.Actor.AnyAsync(e => e.IdActor == id);
        }
    }

}
