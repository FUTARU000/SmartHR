
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Presence")]
    public class Presence
    {
        [Key]
        public int IdPresence { get; set; }

        [Required]
        public DateOnly DatePresence { get; set; }

        public TimeOnly? HeureEntree { get; set; }

        public TimeOnly? HeureSortie { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? NombreHeures { get; set; }

        [StringLength(300)]
        public string? Commentaire { get; set; }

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
