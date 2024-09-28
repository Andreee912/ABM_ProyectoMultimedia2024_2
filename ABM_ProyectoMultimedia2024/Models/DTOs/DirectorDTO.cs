using ABM_ProyectoMultimedia2024.Models.Tables;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ABM_ProyectoMultimedia2024.Models.DTOs
{
    public class DirectorDTO
    {
        [Key]
        [Column("id_director")]
        public int IdDirector { get; set; }

        [Required(ErrorMessage = "El campo Nombre es obligatorio")]
        [StringLength(50)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo Apellido es obligatorio")]
        [StringLength(50)]
        public string Apellido { get; set; }

        [InverseProperty("IdDirectorNavigation")]
        public virtual ICollection<DetalleDirector> DetalleDirector { get; set; } = new List<DetalleDirector>();
    }
}
