
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Candidat")]
    public class Candidat
    {
        [Key]
        public int IdCandidat { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Telephone { get; set; }

        [StringLength(300)]
        public string? Adresse { get; set; }

        [StringLength(100)]
        public string? NiveauEtude { get; set; }

        [Column(TypeName = "decimal(4,1)")]
        public decimal? AnneesExperience { get; set; }
    }
}
