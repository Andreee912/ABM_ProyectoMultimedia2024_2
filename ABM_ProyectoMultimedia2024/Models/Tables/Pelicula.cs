using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Tables;

public partial class Pelicula
{
    [Key]
    [Column("id_pelicula")]
    public int IdPelicula { get; set; }

    [Required]
    [StringLength(500)]
    public string Titulo { get; set; }

    public int Agno { get; set; }

    public int Duracion { get; set; }

    [Required]
    [StringLength(600)]
    public string Sinopsis { get; set; }

    public int Precio { get; set; }

    [Required]
    [StringLength(500)]
    public string Imagen { get; set; }

    [StringLength(500)]
    public string Link { get; set; }

    [InverseProperty("IdPeliculaNavigation")]
    public virtual ICollection<DetalleActor> DetalleActor { get; set; } = new List<DetalleActor>();

    [InverseProperty("IdPeliculaNavigation")]
    public virtual ICollection<DetalleDirector> DetalleDirector { get; set; } = new List<DetalleDirector>();

    [InverseProperty("IdPeliculaNavigation")]
    public virtual ICollection<DetalleGenero> DetalleGenero { get; set; } = new List<DetalleGenero>();

    [InverseProperty("IdPeliculaNavigation")]
    public virtual ICollection<DetallePedido> DetallePedido { get; set; } = new List<DetallePedido>();
}
