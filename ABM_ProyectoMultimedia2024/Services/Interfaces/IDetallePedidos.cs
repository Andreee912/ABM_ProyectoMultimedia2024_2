using ABM_ProyectoMultimedia2024.Models.Tables;

namespace ABM_ProyectoMultimedia2024.Services.Interfaces
{
    public interface IDetallePedidos
    {
        Task<List<DetallePedido>> GetDetallePedidoAsync();
        Task<DetallePedido> GetDetallePedidoDetallsAsync(int id);

        Task<bool> createDetallePedido(DetallePedido d);

        Task<bool> updateDetallePedido(DetallePedido DetallePedido);

        Task<bool> DeleteDetallePedidoAsync(int id);
        Task<bool> DetallePedidoExistsAsync(int id);
        Task<List<Pedido>> GetPedidosAsync();
        Task<List<Pelicula>> GetPeliculasAsync();

    }
}
