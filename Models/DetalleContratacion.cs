using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Obligatorio.Models
{
    [Table("DetalleContratacion")]
    public class DetalleContratacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDetalle { get; set; }

        [Required]
        [Display(Name = "Contratación")]
        public int IdContratacion { get; set; }

        [Required]
        [Range(1, 999999)]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "9999999999999999", ParseLimitsInInvariantCulture = true)]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Precio unitario")]
        public decimal PrecioUnitario { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Subtotal")]
        [Range(typeof(decimal), "0.01", "9999999999999999", ParseLimitsInInvariantCulture = true)]
        public decimal Subtotal { get; set; }

        [ValidateNever]
        public Contratacion Contratacion { get; set; } = null!;
    }
}
