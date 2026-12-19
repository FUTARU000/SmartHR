
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Absence")]
    public class Absence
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
    }
}
