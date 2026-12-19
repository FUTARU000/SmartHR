using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Statut")]
    public class Statut
    {
        [Key]
        public int IdStatut { get; set; }

        [Required]
        [StringLength(100)]
        public string Libelle { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Domaine { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }
    }
}