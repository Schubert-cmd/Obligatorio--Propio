using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio.Models
{
    [Table("Devolucion")]
    public class Devolucion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDevolucion { get; set; }

        [Required]
        [Display(Name = "Depósito")]
        public int IdDeposito { get; set; }

        [Required]
        [Display(Name = "Fecha de devolución")]
        [DataType(DataType.Date)]
        public DateTime FechaDevolucion { get; set; } = DateTime.Today;

        [StringLength(500)]
        [Display(Name = "Observaciones")]
        public string Observaciones { get; set; } = string.Empty;

        public Deposito Deposito { get; set; } = null!;
    }
}
