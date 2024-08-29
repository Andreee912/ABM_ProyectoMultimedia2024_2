using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

[Table("Detalle_Actor")]
public partial class DetalleActor
{
    [Key]
    [Column("id_detalle_Actor")]
    public int IdDetalleActor { get; set; }

    [Column("id_pelicula")]
    public int IdPelicula { get; set; }

    [Column("id_actor")]
    public int IdActor { get; set; }

    [ForeignKey("IdActor")]
    [InverseProperty("DetalleActor")]
    public virtual Actor IdActorNavigation { get; set; } = null!;

    [ForeignKey("IdPelicula")]
    [InverseProperty("DetalleActor")]
    public virtual Pelicula IdPeliculaNavigation { get; set; } = null!;
}
