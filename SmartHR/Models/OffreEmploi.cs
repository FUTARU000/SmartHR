
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("OffreEmploi")]
    public class OffreEmploi
    {
        [Key]
        public int IdOffre { get; set; }

        [Required]
        [StringLength(150)]
        public string Titre { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "nvarchar(max)")]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(max)")]
        public string? CompetencesRequises { get; set; }

        [StringLength(100)]
        public string? NiveauExperience { get; set; }

        [StringLength(80)]
        public string? TypeContrat { get; set; }

        [Required]
        public DateOnly DatePublication { get; set; }

        public DateOnly? DateLimite { get; set; }

        // Foreign keys
        [Required]
        public int IdDepartement { get; set; }

        [Required]
        public int IdStatut { get; set; }

        // Navigation properties
        [ValidateNever]
        [ForeignKey(nameof(IdDepartement))]
        public Departement Departement { get; set; } = null!;

        [ValidateNever]
        [ForeignKey(nameof(IdStatut))]
        public Statut Statut { get; set; } = null!;
    }
}
