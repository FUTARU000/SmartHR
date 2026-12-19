
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Contrat")]
    public class Contrat
    {
        [Key]
        public int IdContrat { get; set; }

        [Required]
        [StringLength(80)]
        public string TypeContrat { get; set; } = string.Empty;

        [Required]
        public DateOnly DateDebut { get; set; }

        public DateOnly? DateFin { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal SalaireBase { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        // Foreign keys
        [Required]
        public int IdEmploye { get; set; }

        [Required]
        public int IdStatut { get; set; }

        // Navigation properties
        [ForeignKey(nameof(IdEmploye))]
        public Employe Employe { get; set; } = null!;

        [ForeignKey(nameof(IdStatut))]
        public Statut Statut { get; set; } = null!;
    }
}
