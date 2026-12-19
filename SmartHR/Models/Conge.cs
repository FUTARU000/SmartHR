
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Conge")]
    public class Conge
    {
        [Key]
        public int IdConge { get; set; }

        [Required]
        [StringLength(80)]
        public string TypeConge { get; set; } = string.Empty;

        [Required]
        public DateOnly DateDebut { get; set; }

        [Required]
        public DateOnly DateFin { get; set; }

        [StringLength(500)]
        public string? Motif { get; set; }

        public DateTime DateDemande { get; set; }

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
