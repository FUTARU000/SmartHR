
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Prime")]
    public class Prime
    {
        [Key]
        public int IdPrime { get; set; }

        [Required]
        [StringLength(150)]
        public string Libelle { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Montant { get; set; }

        [Required]
        public DateOnly DateAttribution { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }

        // Foreign key
        [Required]
        public int IdEmploye { get; set; }

        // Navigation property
        [ValidateNever]
        [ForeignKey(nameof(IdEmploye))]
        public Employe Employe { get; set; } = null!;
    }
}
