using ABM_ProyectoMultimedia2024.Models.Tables;

namespace ABM_ProyectoMultimedia2024.Services.Interfaces
{
    public interface IDetalleGenero
    {
        Task<List<DetalleGenero>> GetDetalleGeneroAsync();
        Task<DetalleGenero> GetDetalleGeneroDetallsAsync(int id);

        Task<bool> createDetalleGenero(DetalleGenero D);

        Task<bool> updateDetalleGenero(DetalleGenero DetalleGenero);

        Task<bool> DeleteDetalleGeneroAsync(int id);
        Task<List<Genero>> GetGenerosAsync();
        Task<List<Pelicula>> GetPeliculasAsync();
        Task<bool> DetalleGeneroExistsAsync(int id);
    }
}
