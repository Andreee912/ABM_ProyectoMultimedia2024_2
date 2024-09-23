using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

public partial class Director
{
    [Key]
    [Column("id_director")]
    public int IdDirector { get; set; }

    [Required]
    [StringLength(50)]
    public string Nombre { get; set; }

    [Required]
    [StringLength(50)]
    public string Apellido { get; set; }

    [InverseProperty("IdDirectorNavigation")]
    public virtual ICollection<DetalleDirector> DetalleDirector { get; set; } = new List<DetalleDirector>();
}
