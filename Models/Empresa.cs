using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Obligatorio.Models
{
    [Table("Empresa")]
    public class Empresa
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Id de empresa")]
        public int IdEmpresa { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Razón social")]
        public string RazonSocial { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "RUT")]
        public string RUT { get; set; } = string.Empty;
    }
}
