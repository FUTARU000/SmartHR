
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("AnalyseCV")]
    public class AnalyseCV
    {
        [Key]
        public int IdAnalyseCV { get; set; }

        [Required]
        public DateTime DateAnalyse { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? CompetencesDetectees { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? FormationsDetectees { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? ExperiencesDetectees { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? ResumeCV { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal? ScoreCorrespondance { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? ResultatAnalyse { get; set; }

        // The application (candidature) this analysis belongs to.
        // Nullable so analyses created before this link still load.
        public int? IdCandidature { get; set; }

        [ValidateNever]
        [ForeignKey(nameof(IdCandidature))]
        public Candidature? Candidature { get; set; }
    }
}
