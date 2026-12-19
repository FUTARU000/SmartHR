
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Administrateur")]
    public class Administrateur
    {
        [Key]
        public int IdAdministrateur { get; set; }

        [Required]
        [StringLength(200)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string MotDePasseHash { get; set; } = string.Empty;

        [Required]
        public DateTime DateCreation { get; set; }

        public DateTime? DerniereConnexion { get; set; }

        [Required]
        public bool EstActif { get; set; }

        // Navigation property
        [ValidateNever]
        public ICollection<JournalAction> JournauxActions { get; set; }
            = new List<JournalAction>();
    }
}
