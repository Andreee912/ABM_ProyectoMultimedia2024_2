using ABM_ProyectoMultimedia2024.Models.Tables;

namespace ABM_ProyectoMultimedia2024.Services.Interfaces
{
    public interface ICliente
    {
        Task<List<Cliente>> GetClienteAsync();
        Task<Cliente> GetClienteDetallsAsync(int id);

        Task<bool> createCliente(Cliente c);

        Task<Cliente> updateCliente(Cliente Cliente);

        Task<bool> DeleteClienteAsync(int id);

        Task<bool> ClienteExistsAsync(int id);
    }
}
