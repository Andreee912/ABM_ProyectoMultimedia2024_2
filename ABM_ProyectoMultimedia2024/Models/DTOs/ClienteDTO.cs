using ABM_ProyectoMultimedia2024.Models.Tables;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ABM_ProyectoMultimedia2024.Models.DTOs
{
    public class ClienteDTO
    {
        [Key]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El campo Nombre es obligatorio")]
        [StringLength(50)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo Apellido1 es obligatorio")]
        [StringLength(50)]
        public string Apellido1 { get; set; }

        [Required(ErrorMessage = "El campo Apellido2 es obligatorio")]
        [StringLength(50)]
        public string Apellido2 { get; set; }

        [Required(ErrorMessage = "El campo Correo es obligatorio")]
        [StringLength(50)]
        public string Correo { get; set; }

        [Required(ErrorMessage = "El campo Telefono es obligatorio")]
        [StringLength(20)]
        public string Telefeno { get; set; }

        [Required(ErrorMessage = "El campo Password es obligatorio")]
        [StringLength(10)]
        public string Password { get; set; }

        [InverseProperty("IdClienteNavigation")]
        public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();
    }
}
