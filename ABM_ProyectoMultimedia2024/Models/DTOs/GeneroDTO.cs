using ABM_ProyectoMultimedia2024.Models.Tables;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ABM_ProyectoMultimedia2024.Models.DTOs
{
    public class GeneroDTO
    {
        [Key]
        [Column("id_genero")]
        public int IdGenero { get; set; }

        [Required(ErrorMessage = "El campo Nombre genero es obligatorio")]
        [Column("Nombre_genero")]
        [StringLength(50)]
        public string NombreGenero { get; set; }

        [InverseProperty("IdGeneroNavigation")]
        public virtual ICollection<DetalleGenero> DetalleGenero { get; set; } = new List<DetalleGenero>();
    }
}
