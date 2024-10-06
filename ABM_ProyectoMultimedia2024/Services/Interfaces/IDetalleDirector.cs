using ABM_ProyectoMultimedia2024.Models.Tables;

namespace ABM_ProyectoMultimedia2024.Services.Interfaces
{
    public interface IDetalleDirector
    {
        Task<List<DetalleDirector>> GetDetalleDirectorAsync();
        Task<DetalleDirector> GetDetalleDirectorDetallsAsync(int id);

        Task<bool> createDetalleDirector(DetalleDirector D);

        Task<bool> updateDetalleDirector(DetalleDirector DetalleDirector);

        Task<bool> DeleteDetalleDirectorAsync(int id);
        Task<List<Director>> GetDirectoresAsync();
        Task<List<Pelicula>> GetPeliculasAsync();
        Task<bool> DetalleDirectorExistsAsync(int id);
    }
}
