using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

public partial class Direccion
{
    [Key]
    [Column("id_Direccion")]
    public int IdDireccion { get; set; }

    [Required]
    [StringLength(50)]
    public string Ciudad { get; set; }

    [Required]
    [StringLength(50)]
    public string Region { get; set; }

    [Required]
    [StringLength(50)]
    public string Pais { get; set; }

    [Required]
    [StringLength(30)]
    public string CodigoPostal { get; set; }

    [InverseProperty("IdDireccionNavigation")]
    public virtual ICollection<DetalleDireccion> DetalleDireccion { get; set; } = new List<DetalleDireccion>();
}
