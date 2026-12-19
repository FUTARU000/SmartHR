
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Employe")]
    public class Employe
    {
        [Key]
        public int IdEmploye { get; set; }

        [Required]
        [StringLength(30)]
        public string Matricule { get; set; } = string.Empty;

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

        public DateOnly? DateNaissance { get; set; }

        public DateOnly DateEmbauche { get; set; }

        [StringLength(20)]
        public string? Sexe { get; set; }

        [StringLength(100)]
        public string? NiveauEtude { get; set; }

        // Foreign keys
        public int IdDepartement { get; set; }

        public int IdPoste { get; set; }

        public int IdStatut { get; set; }

        public DateTime DateCreation { get; set; }

        // Navigation properties
        [ValidateNever]
        [ForeignKey(nameof(IdDepartement))]
        public Departement Departement { get; set; } = null!;

        [ValidateNever]
        [ForeignKey(nameof(IdPoste))]
        public Poste Poste { get; set; } = null!;

        [ValidateNever]
        [ForeignKey(nameof(IdStatut))]
        public Statut Statut { get; set; } = null!;
    }
}
