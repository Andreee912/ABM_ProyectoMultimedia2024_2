using ABM_ProyectoMultimedia2024.Models.Tables;

namespace ABM_ProyectoMultimedia2024.Services.Interfaces
{
    public interface IPedido
    {
        Task<List<Pedido>> GetPedidoAsync();
        Task<Pedido> GetPedidoDetallsAsync(int id);

        Task<bool> createPedido(Pedido p);
        Task<bool> createDetallesPedido(List<DetallePedido> detalles);
        Task<Pedido> updatePedido(Pedido Pedido);

        Task<bool> DeletePedidoAsync(int id);

        Task<List<Cliente>> GetClientesAsync();
        Task<bool> PedidoExistsAsync(int id);




    }
}
