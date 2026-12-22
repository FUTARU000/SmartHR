
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Evaluation")]
    public class Evaluation
    {
        [Key]
        public int IdEvaluation { get; set; }

        [Required]
        public DateOnly DateEvaluation { get; set; }

        [Required]
        [Range(0, 20, ErrorMessage = "La note doit être entre 0 et 20.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Note { get; set; }

        [StringLength(1000)]
        public string? Commentaire { get; set; }

        [StringLength(1000)]
        public string? PointsForts { get; set; }

        [StringLength(1000)]
        public string? PointsAmelioration { get; set; }

        // Foreign keys
        [Required]
        public int IdEmploye { get; set; }

        public int? IdObjectif { get; set; }

        // Navigation properties
        [ValidateNever]
        [ForeignKey(nameof(IdEmploye))]
        public Employe Employe { get; set; } = null!;

        [ValidateNever]
        [ForeignKey(nameof(IdObjectif))]
        public Objectif? Objectif { get; set; }
    }
}
