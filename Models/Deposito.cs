using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio.Models
{
    [Table("Deposito")]
    public class Deposito
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDeposito { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Nombre del equipo")]
        public string NombreEquipo { get; set; } = string.Empty;

        [Required]
        [Range(0, 999999)]
        [Display(Name = "Stock")]
        public int Stock { get; set; }
    }
}
