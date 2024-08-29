using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

[Table("Detalle_genero")]
public partial class DetalleGenero
{
    [Key]
    [Column("id_detalle_Genero")]
    public int IdDetalleGenero { get; set; }

    [Column("id_pelicula")]
    public int IdPelicula { get; set; }

    [Column("id_genero")]
    public int IdGenero { get; set; }

    [ForeignKey("IdGenero")]
    [InverseProperty("DetalleGenero")]
    public virtual Genero IdGeneroNavigation { get; set; } = null!;

    [ForeignKey("IdPelicula")]
    [InverseProperty("DetalleGenero")]
    public virtual Pelicula IdPeliculaNavigation { get; set; } = null!;
}
