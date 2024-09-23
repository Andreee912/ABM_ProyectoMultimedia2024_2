using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

public partial class Actor
{
    [Key]
    [Column("id_actor")]
    public int IdActor { get; set; }

    [Required]
    [StringLength(50)]
    public string Nombre { get; set; }

    [Required]
    [StringLength(50)]
    public string Apellido { get; set; }

    [InverseProperty("IdActorNavigation")]
    public virtual ICollection<DetalleActor> DetalleActor { get; set; } = new List<DetalleActor>();
}
