using ABM_ProyectoMultimedia2024.Models.Tables;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ABM_ProyectoMultimedia2024.Models.DTOs
{
    public class DireccionDTO
    {
        [Key]
        [Column("id_Direccion")]
        public int IdDireccion { get; set; }

        [Required(ErrorMessage = "El campo Ciudad es obligatorio")]
        [StringLength(50)]
        public string Ciudad { get; set; }

        [Required(ErrorMessage = "El campo Region es obligatorio")]
        [StringLength(50)]
        public string Region { get; set; }

        [Required(ErrorMessage = "El campo Pais es obligatorio")]
        [StringLength(50)]
        public string Pais { get; set; }

        [Required(ErrorMessage = "El campo Codigo Postal es obligatorio")]
        [StringLength(30)]
        public string CodigoPostal { get; set; }

        [InverseProperty("IdDireccionNavigation")]
        public virtual ICollection<DetalleDireccion> DetalleDireccion { get; set; } = new List<DetalleDireccion>();
    }
}
