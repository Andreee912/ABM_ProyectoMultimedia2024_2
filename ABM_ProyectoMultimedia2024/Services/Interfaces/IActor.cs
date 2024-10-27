using ABM_ProyectoMultimedia2024.Models.Tables;

namespace ABM_ProyectoMultimedia2024.Services.Interfaces
{
    public interface IActor
    {
        Task<List<Actor>> GetActorAsync();
        Task<Actor> GetActorDetallsAsync(int id);

        Task<bool> createActor(Actor A);

        Task<Actor> updateActor(Actor Actor);

        Task<bool> DeleteActorAsync(int id);
        Task<bool> ActorExistsAsync(int id);
    }
}
