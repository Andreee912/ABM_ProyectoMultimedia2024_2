using ABM_ProyectoMultimedia2024.Models.Tables;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ABM_ProyectoMultimedia2024.Models.DTOs
{
    public class PedidoDTO
    {
        [Key]
        [Column("id_pedido")]
        public int IdPedido { get; set; }

        [Required(ErrorMessage = "El campo Fecha pedido es obligatorio")]
        [Column("Fecha_pedido", TypeName = "datetime")]
        public DateTime? FechaPedido { get; set; }

        [Required(ErrorMessage ="El campo Total es obligatorio")]
        public int? Total { get; set; }

        [Required(ErrorMessage = "El campo Descripcion es obligatorio")]
        [StringLength(500)]
        public string Descripcion { get; set; }

        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [InverseProperty("IdPedidoNavigation")]
        public virtual ICollection<DetallePedido> DetallePedido { get; set; } = new List<DetallePedido>();

        [ForeignKey("IdCliente")]
        [InverseProperty("Pedido")]
        public virtual Cliente IdClienteNavigation { get; set; }
    }
}
