
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Presence")]
    public class Presence : IValidatableObject
    {
        [Key]
        public int IdPresence { get; set; }

        [Required]
        public DateOnly DatePresence { get; set; }

        public TimeOnly? HeureEntree { get; set; }

        public TimeOnly? HeureSortie { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? NombreHeures { get; set; }

        [StringLength(300)]
        public string? Commentaire { get; set; }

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
            if (HeureEntree.HasValue && HeureSortie.HasValue && HeureSortie.Value < HeureEntree.Value)
                yield return new ValidationResult(
                    "L'heure de sortie doit être après l'heure d'entrée.", new[] { nameof(HeureSortie) });

            if (NombreHeures.HasValue && NombreHeures.Value < 0)
                yield return new ValidationResult(
                    "Le nombre d'heures ne peut pas être négatif.", new[] { nameof(NombreHeures) });
        }
    }
}
