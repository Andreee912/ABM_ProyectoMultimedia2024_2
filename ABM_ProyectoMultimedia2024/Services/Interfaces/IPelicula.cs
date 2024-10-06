using ABM_ProyectoMultimedia2024.Models.Tables;

namespace ABM_ProyectoMultimedia2024.Services.Interfaces
{
    public interface IPelicula
    {
        Task<List<Pelicula>> GetPeliculaAsync();
        Task<Pelicula> GetPeliculaDetallsAsync(int id);

        Task<bool> createPelicula(Pelicula p);

        Task<bool> updatePelicula(Pelicula pelicula);

        Task<bool> DeletePeliculaAsync(int id);

        Task<bool> PeliculaExistsAsync(int id);


    }
}
