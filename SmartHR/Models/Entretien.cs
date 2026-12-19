
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Entretien")]
    public class Entretien
    {
        [Key]
        public int IdEntretien { get; set; }

        [Required]
        public DateTime DateEntretien { get; set; }

        [StringLength(80)]
        public string? TypeEntretien { get; set; }

        [StringLength(200)]
        public string? Lieu { get; set; }

        [StringLength(1000)]
        public string? Evaluation { get; set; }

        [StringLength(300)]
        public string? Resultat { get; set; }

        // Foreign key
        [Required]
        public int IdCandidature { get; set; }

        // Navigation property
        [ValidateNever]
        [ForeignKey(nameof(IdCandidature))]
        public Candidature Candidature { get; set; } = null!;
    }
}
