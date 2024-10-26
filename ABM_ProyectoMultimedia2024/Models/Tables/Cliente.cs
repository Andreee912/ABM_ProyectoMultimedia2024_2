using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

public partial class Cliente
{
    [Key]
    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [Required]
    [StringLength(50)]
    public string Nombre { get; set; }

    [Required]
    [StringLength(50)]
    public string Apellido1 { get; set; }

    [Required]
    [StringLength(50)]
    public string Apellido2 { get; set; }

    [Required]
    [StringLength(50)]
    public string Correo { get; set; }

    [Required]
    [StringLength(20)]
    public string Telefeno { get; set; }

    [Required]
    [StringLength(10)]
    public string Password { get; set; }

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<DetalleDireccion> DetalleDireccion { get; set; } = new List<DetalleDireccion>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();
}
