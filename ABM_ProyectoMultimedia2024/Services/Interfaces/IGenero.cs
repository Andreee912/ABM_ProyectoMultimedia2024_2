using ABM_ProyectoMultimedia2024.Models.Tables;

namespace ABM_ProyectoMultimedia2024.Services.Interfaces
{
    public interface IGenero
    {
        Task<List<Genero>> GetGeneroAsync();
        Task<Genero> GetGeneroDetallsAsync(int id);

        Task<bool> createGenero(Genero G);

        Task<Genero> updateGenero(Genero Genero);

        Task<bool> DeleteGeneroAsync(int id);
        Task<bool> GeneroExistsAsync(int id);
    }
}
