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

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [StringLength(50)]
    public string Apellido1 { get; set; } = null!;

    [StringLength(50)]
    public string Apellido2 { get; set; } = null!;

    [StringLength(50)]
    public string Correo { get; set; } = null!;

    [StringLength(20)]
    public string Telefeno { get; set; } = null!;

    [StringLength(10)]
    public string Password { get; set; } = null!;

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();
}
