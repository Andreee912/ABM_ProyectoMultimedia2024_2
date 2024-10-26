using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

[Table("Detalle_Direccion")]
public partial class DetalleDireccion
{
    [Key]
    [Column("id_detalle_Direccion")]
    public int IdDetalleDireccion { get; set; }

    [Column("id_Direccion")]
    public int IdDireccion { get; set; }

    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [ForeignKey("IdCliente")]
    [InverseProperty("DetalleDireccion")]
    public virtual Cliente IdClienteNavigation { get; set; }

    [ForeignKey("IdDireccion")]
    [InverseProperty("DetalleDireccion")]
    public virtual Direccion IdDireccionNavigation { get; set; }
}
