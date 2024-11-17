using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

[Table("Detalle_Pedido")]
public partial class DetallePedido
{
    [Key]
    [Column("id_detalle_Pedido")]
    public int IdDetallePedido { get; set; }

    [Column("id_pelicula")]
    public int IdPelicula { get; set; }

    [Column("id_pedido")]
    public int IdPedido { get; set; }

    public int? PrecioUnitario { get; set; }

    public int? Cantidad { get; set; }

    [ForeignKey("IdPedido")]
    [InverseProperty("DetallePedido")]
    public virtual Pedido IdPedidoNavigation { get; set; }

    [ForeignKey("IdPelicula")]
    [InverseProperty("DetallePedido")]
    public virtual Pelicula IdPeliculaNavigation { get; set; }
}
