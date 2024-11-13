using ABM_ProyectoMultimedia2024.Models.Tables;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ABM_ProyectoMultimedia2024.Models.DTOs
{
    public class PeliculaDTO
    {
        [Key]
        [Column("id_pelicula")]
        public int IdPelicula { get; set; }


        [Required(ErrorMessage = "El campo titulo es obligatorio")]
        [StringLength(500)]
        public string Titulo { get; set; }
        [Required(ErrorMessage = "El campo duracion es obligatorio")]
        public int? Duracion { get; set; }

        [Required(ErrorMessage = "El campo Sinopsis es obligatorio")]
        [StringLength(600)]
        public string Sinopsis { get; set; }

        [Required(ErrorMessage = "El campo precio es obligatorio" )]
        public int? Precio { get; set; }

        [Required(ErrorMessage = "El campo Año es obligatorio")]
        public int? Agno { get; set; }

        [Required(ErrorMessage = "El campo imagen es obligatorio")]
        [StringLength(500)]
        public string Imagen { get; set; }

        [Required(ErrorMessage = "El campo Link es obligatorio")]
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
}
