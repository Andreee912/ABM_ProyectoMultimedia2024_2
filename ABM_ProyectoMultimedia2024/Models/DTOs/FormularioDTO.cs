namespace ABM_ProyectoMultimedia2024.Models.DTOs
{
    public class FormularioDTO
    {
        public int IdCliente { get; set; }
        public int IdDireccion { get; set; }

        public int IdPelicula { get; set; }

        public string Descripcion { get; set; }
        public int? Total { get; set; }

        public List<DetallePedidoDTO> DetallesPedido { get; set; }
        public FormularioDTO() { DetallesPedido = new List<DetallePedidoDTO>(); }
    }
}
