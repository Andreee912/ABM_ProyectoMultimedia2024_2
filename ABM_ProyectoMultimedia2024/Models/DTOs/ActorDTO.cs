using ABM_ProyectoMultimedia2024.Models.Tables;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ABM_ProyectoMultimedia2024.Models.DTOs
{
    public class ActorDTO
    {
        [Key]
        [Column("id_actor")]
        public int IdActor { get; set; }

        [Required(ErrorMessage = "El campo Nombre es obligatorio")]
        [StringLength(50)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo Apellido es obligatori")]
        [StringLength(50)]
        public string Apellido { get; set; }

        [InverseProperty("IdActorNavigation")]
        public virtual ICollection<DetalleActor> DetalleActor { get; set; } = new List<DetalleActor>();
    }
}
