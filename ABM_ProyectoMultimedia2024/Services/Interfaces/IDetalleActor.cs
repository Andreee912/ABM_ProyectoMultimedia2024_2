using ABM_ProyectoMultimedia2024.Models.Tables;

namespace ABM_ProyectoMultimedia2024.Services.Interfaces
{
    public interface IDetalleActor
    {
        Task<List<DetalleActor>> GetDetalleActorAsync();
        Task<DetalleActor> GetDetalleActorDetallsAsync(int id);

        Task<bool> createDetalleActor(DetalleActor D);

        Task<bool> updateDetalleActor(DetalleActor DetalleActor);

        Task<bool> DeleteDetalleActorAsync(int id);
        Task<List<Actor>> GetActoresAsync();
        Task<List<Pelicula>> GetPeliculasAsync();
        Task<bool> DetalleActorExistsAsync(int id);
    }
}
