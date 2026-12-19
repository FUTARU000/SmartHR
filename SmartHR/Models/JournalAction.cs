
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("JournalAction")]
    public class JournalAction
    {
        [Key]
        public int IdJournal { get; set; }

        [Required]
        [StringLength(300)]
        public string ActionEffectuee { get; set; } = string.Empty;

        [StringLength(200)]
        public string? TableConcernee { get; set; }

        public int? IdEnregistrement { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        [Required]
        public DateTime DateAction { get; set; }

        [StringLength(100)]
        public string? AdresseIP { get; set; }

        public int? IdAdministrateur { get; set; }

        // Navigation property
        [ValidateNever]
        [ForeignKey(nameof(IdAdministrateur))]
        public Administrateur? Administrateur { get; set; }
    }
}
