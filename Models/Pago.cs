using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio.Models
{
    [Table("Pago")]
    public class Pago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdPago { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "9999999999999999", ParseLimitsInInvariantCulture = true)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Importe { get; set; }

        [Required]
        [StringLength(100)]
        public string MedioPago { get; set; } = string.Empty;

        [Required]
        public int IdContratacion { get; set; }

        public Contratacion Contratacion { get; set; } = null!;
    }
}
