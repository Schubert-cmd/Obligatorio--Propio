using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio.Models
{
    [Table("Organizacion")]
    public class Organizacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Id de organización")]
        public int IdOrganizacion { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Nombre de organización")]
        public string NombreOrganizacion { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        [Display(Name = "Identificación")]
        public string Identificacion { get; set; } = string.Empty;
    }
}
