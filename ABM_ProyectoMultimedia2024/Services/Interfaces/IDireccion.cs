using ABM_ProyectoMultimedia2024.Models.Tables;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ABM_ProyectoMultimedia2024.Services.Interfaces
{
    public interface IDireccion
    {
        Task<List<Direccion>> GetDireccionAsync();
        Task<Direccion> GetDireccionDetallsAsync(int id);

        Task<bool> createDireccion(Direccion d);

        Task<Direccion> updateDireccion(Direccion direccion);

        Task<bool> DeleteDireccionAsync(int id);

        Task<bool> DireccionExistsAsync(int id);

        Task<List<SelectListItem>> GetFormattedDireccionesAsync();

        Task<List<SelectListItem>> GetDireccionesByClienteAsync(int clienteId);
    }
}
