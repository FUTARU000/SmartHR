
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Conge")]
    public class Conge : IValidatableObject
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
        [ValidateNever]
        [ForeignKey(nameof(IdEmploye))]
        public Employe Employe { get; set; } = null!;

        [ValidateNever]
        [ForeignKey(nameof(IdStatut))]
        public Statut Statut { get; set; } = null!;

        // Same rules as the CHECK constraints in the database,
        // shown as form errors instead of a SQL exception.
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DateFin < DateDebut)
                yield return new ValidationResult(
                    "La date de fin doit être après la date de début.", new[] { nameof(DateFin) });
        }
    }
}
