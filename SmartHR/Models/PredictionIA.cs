
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("PredictionIA")]
    public class PredictionIA
    {
        [Key]
        public int IdPrediction { get; set; }

        [Required]
        public DateTime DatePrediction { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal? Score { get; set; }

        [StringLength(50)]
        public string? NiveauRisque { get; set; }

        [StringLength(1000)]
        public string? Resultat { get; set; }

        [StringLength(1000)]
        public string? Recommandation { get; set; }

        [StringLength(50)]
        public string? VersionModele { get; set; }

        // Foreign key
        [Required]
        public int IdEmploye { get; set; }

        // Navigation property
        [ValidateNever]
        [ForeignKey(nameof(IdEmploye))]
        public Employe Employe { get; set; } = null!;

        // What was predicted (e.g. "Risque de départ"). Nullable for older rows.
        public int? IdTypePrediction { get; set; }

        [ValidateNever]
        [ForeignKey(nameof(IdTypePrediction))]
        public TypePrediction? TypePrediction { get; set; }
    }
}
