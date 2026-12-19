
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHR.Models
{
    [Table("DashboardBI")]
    public class DashboardBI
    {
        [Key]
        public int IdDashboard { get; set; }

        [Required]
        public DateTime DateCalcul { get; set; }

        [Required]
        public int NombreEmployes { get; set; }

        [Required]
        public int NombreDepartements { get; set; }

        [Required]
        public int NombreCandidatures { get; set; }

        [Required]
        public int NombreRecrutements { get; set; }

        [Required]
        public int NombreAbsences { get; set; }

        [Required]
        public int NombreConges { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal? TauxAbsence { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal? SalaireMoyen { get; set; }

        [StringLength(1000)]
        public string? Commentaire { get; set; }
    }
}
