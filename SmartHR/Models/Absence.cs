
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Absence")]
    public class Absence : IValidatableObject
    {
        [Key]
        public int IdAbsence { get; set; }

        [Required]
        public DateOnly DateDebut { get; set; }

        [Required]
        public DateOnly DateFin { get; set; }

        [Required]
        [StringLength(100)]
        public string TypeAbsence { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Motif { get; set; }

        [StringLength(500)]
        public string? Justificatif { get; set; }

        // Foreign key
        [Required]
        public int IdEmploye { get; set; }

        // Navigation property
        [ValidateNever]
        [ForeignKey(nameof(IdEmploye))]
        public Employe Employe { get; set; } = null!;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DateFin < DateDebut)
                yield return new ValidationResult(
                    "La date de fin doit être après la date de début.", new[] { nameof(DateFin) });
        }
    }
}
