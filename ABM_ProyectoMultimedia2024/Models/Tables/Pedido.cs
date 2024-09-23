using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

public partial class Pedido
{
    [Key]
    [Column("id_pedido")]
    public int IdPedido { get; set; }

    [Column("Fecha_pedido", TypeName = "datetime")]
    public DateTime FechaPedido { get; set; }

    public int Total { get; set; }

    [Required]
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
