
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Objectif")]
    public class Objectif
    {
        [Key]
        public int IdObjectif { get; set; }

        [Required]
        [StringLength(150)]
        public string Titre { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public DateOnly DateDebut { get; set; }

        [Required]
        public DateOnly DateFin { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal PourcentageProgression { get; set; }

        // Foreign keys
        [Required]
        public int IdEmploye { get; set; }

        [Required]
        public int IdStatut { get; set; }

        // Navigation properties
        [ValidateNever]
        [ForeignKey(nameof(IdEmploye))]
        public Employe Employe { get; set; } = null!;

        [ValidateNever]
        [ForeignKey(nameof(IdStatut))]
        public Statut Statut { get; set; } = null!;
    }
}
