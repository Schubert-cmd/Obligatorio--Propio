using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio.Models
{
    [Table("AsignacionUnidad")]
    public class AsignacionUnidad
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Id de asignación")]
        public int IdAsignacion { get; set; }

        [Required]
        [Display(Name = "Fecha de asignación")]
        [DataType(DataType.Date)]
        public DateTime FechaAsignacion { get; set; } = DateTime.Today;

        [Required]
        [StringLength(150)]
        [Display(Name = "Unidad")]
        public string Unidad { get; set; } = string.Empty;

        [Display(Name = "Sustituir unidad")]
        public bool SustituirUnidad { get; set; }
    }
}
