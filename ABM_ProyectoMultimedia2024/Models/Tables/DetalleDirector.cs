using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

[Table("Detalle_Director")]
public partial class DetalleDirector
{
    [Key]
    [Column("id_detalle_Director")]
    public int IdDetalleDirector { get; set; }

    [Column("id_director")]
    public int IdDirector { get; set; }

    [Column("id_pelicula")]
    public int IdPelicula { get; set; }

    [ForeignKey("IdDirector")]
    [InverseProperty("DetalleDirector")]
    public virtual Director IdDirectorNavigation { get; set; } = null!;

    [ForeignKey("IdPelicula")]
    [InverseProperty("DetalleDirector")]
    public virtual Pelicula IdPeliculaNavigation { get; set; } = null!;
}
