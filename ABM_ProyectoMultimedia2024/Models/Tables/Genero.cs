using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

public partial class Genero
{
    [Key]
    [Column("id_genero")]
    public int IdGenero { get; set; }

    [Required]
    [Column("Nombre_genero")]
    [StringLength(50)]
    public string NombreGenero { get; set; }

    [InverseProperty("IdGeneroNavigation")]
    public virtual ICollection<DetalleGenero> DetalleGenero { get; set; } = new List<DetalleGenero>();
}
