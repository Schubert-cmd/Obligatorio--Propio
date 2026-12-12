using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio.Models
{
    [Table("Evento")]
    public class Evento : IValidatableObject
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdEvento { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Ubicacion { get; set; } = string.Empty;

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int CantidadAsistentes { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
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
