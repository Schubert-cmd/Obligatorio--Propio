using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio.Models
{
    [Table("TipoEquipamiento")]
    public class TipoEquipamiento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdTipo { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public string Caracteristicas { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000000)]
        [Column(TypeName = "decimal(28,10)")]
        public decimal PrecioAlquiler { get; set; }

        [Required]
        [StringLength(100)]
        public string ModalidadControl { get; set; } = string.Empty;
    }
}
