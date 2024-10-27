using ABM_ProyectoMultimedia2024.Models.Tables;

namespace ABM_ProyectoMultimedia2024.Services.Interfaces
{
    public interface IDirector
    {
        Task<List<Director>> GetDirectorAsync();
        Task<Director> GetDirectorDetallsAsync(int id);

        Task<bool> createDirector(Director D);

        Task<Director> updateDirector(Director Director);

        Task<bool> DeleteDirectorAsync(int id);
        Task<bool> DirectorExistsAsync(int id);
    }
}
