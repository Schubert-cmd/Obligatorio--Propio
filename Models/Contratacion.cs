using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio.Models
{
    [Table("Contratacion")]
    public class Contratacion : IValidatableObject
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdContratacion { get; set; }

        [Required]
        public DateTime FechaContratacion { get; set; } = DateTime.Today;

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required(ErrorMessage = "El importe total es obligatorio.")]
        [Range(typeof(decimal), "0.01", "9999999999999999", ErrorMessage = "El importe total debe ser mayor que cero.", ParseLimitsInInvariantCulture = true)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ImporteTotal { get; set; }

        [NotMapped]
        public decimal SaldoPendiente => CalcularSaldo();

        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();

        public ICollection<CargoAdicional> CargosAdicionales { get; set; } = new List<CargoAdicional>();

        public ICollection<DetalleContratacion> DetallesContratacion { get; set; } = new List<DetalleContratacion>();

        public decimal CalcularSaldo()
        {
            return ImporteTotal
                + CargosAdicionales.Sum(cargo => cargo.Importe)
                - Pagos.Sum(pago => pago.Importe);
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FechaContratacion == default)
            {
                yield return new ValidationResult(
                    "La fecha de contratación es obligatoria.",
                    new[] { nameof(FechaContratacion) });
            }

            if (FechaInicio == default)
            {
                yield return new ValidationResult(
                    "La fecha de inicio es obligatoria.",
                    new[] { nameof(FechaInicio) });
            }

            if (FechaFin == default)
            {
                yield return new ValidationResult(
                    "La fecha de fin es obligatoria.",
                    new[] { nameof(FechaFin) });
            }

            if (FechaFin < FechaInicio)
            {
                yield return new ValidationResult(
                    "La fecha de fin debe ser mayor o igual a la fecha de inicio.",
                    new[] { nameof(FechaFin) });
            }
        }
    }
}
