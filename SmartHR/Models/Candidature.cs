
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Candidature")]
    public class Candidature
    {
        [Key]
        public int IdCandidature { get; set; }

        [Required]
        public DateTime DateCandidature { get; set; }

        [Required]
        [StringLength(500)]
        public string CheminCV { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? LettreMotivation { get; set; }

        [StringLength(1000)]
        public string? Commentaire { get; set; }

        // Foreign keys
        [Required]
        public int IdCandidat { get; set; }

        [Required]
        public int IdOffre { get; set; }

        [Required]
        public int IdStatut { get; set; }

        // Navigation properties
        [ValidateNever]
        [ForeignKey(nameof(IdCandidat))]
        public Candidat Candidat { get; set; } = null!;

        [ValidateNever]
        [ForeignKey(nameof(IdOffre))]
        public OffreEmploi OffreEmploi { get; set; } = null!;

        [ValidateNever]
        [ForeignKey(nameof(IdStatut))]
        public Statut Statut { get; set; } = null!;
    }
}
