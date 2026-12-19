
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Salaire")]
    public class Salaire
    {
        [Key]
        public int IdSalaire { get; set; }

        [Required]
        public int Mois { get; set; }

        [Required]
        public int Annee { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal SalaireBrut { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal SalaireNet { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Retenues { get; set; }

        public DateOnly? DatePaiement { get; set; }

        [StringLength(300)]
        public string? Commentaire { get; set; }

        // Foreign key
        [Required]
        public int IdEmploye { get; set; }

        // Navigation property
        [ValidateNever]
        [ForeignKey(nameof(IdEmploye))]
        public Employe Employe { get; set; } = null!;
    }
}
