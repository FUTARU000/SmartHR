
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("Poste")]
    public class Poste
    {
        [Key]
        public int IdPoste { get; set; }

        [Required]
        [StringLength(150)]
        public string Intitule { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal? SalaireMin { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal? SalaireMax { get; set; }

        [Required]
        public int IdDepartement { get; set; }

        [ValidateNever]
        [ForeignKey("IdDepartement")]
        public Departement Departement { get; set; } = null!;
    }
}
