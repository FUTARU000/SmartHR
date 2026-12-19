
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Contrat")]
    public class Contrat : IValidatableObject
    {
        [Key]
        public int IdContrat { get; set; }

        [Required]
        [StringLength(80)]
        public string TypeContrat { get; set; } = string.Empty;

        [Required]
        public DateOnly DateDebut { get; set; }

        public DateOnly? DateFin { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal SalaireBase { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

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
            if (DateFin.HasValue && DateFin.Value < DateDebut)
                yield return new ValidationResult(
                    "La date de fin doit être après la date de début.", new[] { nameof(DateFin) });

            if (SalaireBase < 0)
                yield return new ValidationResult(
                    "Le salaire de base ne peut pas être négatif.", new[] { nameof(SalaireBase) });
        }
    }
}
