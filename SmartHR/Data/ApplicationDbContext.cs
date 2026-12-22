
using Microsoft.EntityFrameworkCore;
using SmartHR.Models;

namespace SmartHR.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // =========================
        // DATABASE TABLES
        // =========================

        public DbSet<Departement> Departements { get; set; }
        public DbSet<Poste> Postes { get; set; }
        public DbSet<Statut> Statuts { get; set; }
        public DbSet<Employe> Employes { get; set; }
        public DbSet<Contrat> Contrats { get; set; }
        public DbSet<Conge> Conges { get; set; }
        public DbSet<Presence> Presences { get; set; }
        public DbSet<Absence> Absences { get; set; }
        public DbSet<Salaire> Salaires { get; set; }
        public DbSet<Prime> Primes { get; set; }
        public DbSet<OffreEmploi> OffresEmploi { get; set; }
        public DbSet<Candidat> Candidats { get; set; }
        public DbSet<Candidature> Candidatures { get; set; }
        public DbSet<Entretien> Entretiens { get; set; }
        public DbSet<Objectif> Objectifs { get; set; }
        public DbSet<Evaluation> Evaluations { get; set; }
        public DbSet<TypePrediction> TypesPrediction { get; set; }
        public DbSet<PredictionIA> PredictionsIA { get; set; }
        public DbSet<AnalyseCV> AnalysesCV { get; set; }
        public DbSet<DashboardBI> DashboardsBI { get; set; }
        public DbSet<JournalAction> JournauxActions { get; set; }
        public DbSet<Administrateur> Administrateurs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // STATUT
            // =========================

            modelBuilder.Entity<Statut>()
                .HasIndex(s => new { s.Libelle, s.Domaine })
                .IsUnique()
                .HasDatabaseName("UQ_Statut_Libelle_Domaine");

            modelBuilder.Entity<Statut>()
                .HasIndex(s => new { s.IdStatut, s.Domaine })
                .IsUnique()
                .HasDatabaseName("UQ_Statut_Id_Domaine");

            // =========================
            // EMPLOYE
            // =========================

            modelBuilder.Entity<Employe>()
                .HasIndex(e => e.Matricule)
                .IsUnique();

            modelBuilder.Entity<Employe>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<Employe>()
                .Property(e => e.DateCreation)
                .HasDefaultValueSql("SYSDATETIME()");

            modelBuilder.Entity<Employe>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Employe_Sexe",
                    "[Sexe] IS NULL OR [Sexe] IN (N'Homme', N'Femme', N'Autre')"));

            modelBuilder.Entity<Employe>()
                .HasOne(e => e.Departement)
                .WithMany()
                .HasForeignKey(e => e.IdDepartement)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employe>()
                .HasOne(e => e.Poste)
                .WithMany()
                .HasForeignKey(e => e.IdPoste)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employe>()
                .HasOne(e => e.Statut)
                .WithMany()
                .HasForeignKey(e => e.IdStatut)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // CONTRAT
            // =========================

            modelBuilder.Entity<Contrat>()
                .HasIndex(c => c.IdEmploye)
                .HasDatabaseName("IX_Contrat_Employe");

            modelBuilder.Entity<Contrat>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Contrat_Dates",
                        "[DateFin] IS NULL OR [DateFin] >= [DateDebut]");

                    t.HasCheckConstraint(
                        "CK_Contrat_Salaire",
                        "[SalaireBase] >= 0");
                });

            modelBuilder.Entity<Contrat>()
                .HasOne(c => c.Employe)
                .WithMany()
                .HasForeignKey(c => c.IdEmploye)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contrat>()
                .HasOne(c => c.Statut)
                .WithMany()
                .HasForeignKey(c => c.IdStatut)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // CONGE
            // =========================

            modelBuilder.Entity<Conge>()
                .Property(c => c.DateDemande)
                .HasDefaultValueSql("SYSDATETIME()");

            modelBuilder.Entity<Conge>()
                .HasIndex(c => c.IdEmploye)
                .HasDatabaseName("IX_Conge_Employe");

            modelBuilder.Entity<Conge>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Conge_Dates",
                    "[DateFin] >= [DateDebut]"));

            modelBuilder.Entity<Conge>()
                .HasOne(c => c.Employe)
                .WithMany()
                .HasForeignKey(c => c.IdEmploye)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Conge>()
                .HasOne(c => c.Statut)
                .WithMany()
                .HasForeignKey(c => c.IdStatut)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // PRESENCE
            // =========================

            modelBuilder.Entity<Presence>()
                .HasIndex(p => new { p.IdEmploye, p.DatePresence })
                .IsUnique()
                .HasDatabaseName("UQ_Presence_Employe_Date");

            modelBuilder.Entity<Presence>()
                .HasIndex(p => p.DatePresence)
                .HasDatabaseName("IX_Presence_Date");

            modelBuilder.Entity<Presence>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Presence_Heures",
                    "([HeureEntree] IS NULL OR [HeureSortie] IS NULL OR [HeureSortie] >= [HeureEntree]) AND ([NombreHeures] IS NULL OR [NombreHeures] >= 0)"));

            modelBuilder.Entity<Presence>()
                .HasOne(p => p.Employe)
                .WithMany()
                .HasForeignKey(p => p.IdEmploye)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Presence>()
                .HasOne(p => p.Statut)
                .WithMany()
                .HasForeignKey(p => p.IdStatut)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // ABSENCE
            // =========================

            modelBuilder.Entity<Absence>()
                .HasIndex(a => a.IdEmploye)
                .HasDatabaseName("IX_Absence_Employe");

            modelBuilder.Entity<Absence>()
                .HasOne(a => a.Employe)
                .WithMany()
                .HasForeignKey(a => a.IdEmploye)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // SALAIRE
            // =========================

            modelBuilder.Entity<Salaire>()
                .HasOne(s => s.Employe)
                .WithMany()
                .HasForeignKey(s => s.IdEmploye)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // PRIME
            // =========================

            modelBuilder.Entity<Prime>()
                .HasOne(p => p.Employe)
                .WithMany()
                .HasForeignKey(p => p.IdEmploye)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // OFFRE EMPLOI
            // =========================

            modelBuilder.Entity<OffreEmploi>()
                .HasOne(o => o.Departement)
                .WithMany()
                .HasForeignKey(o => o.IdDepartement)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OffreEmploi>()
                .HasOne(o => o.Statut)
                .WithMany()
                .HasForeignKey(o => o.IdStatut)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // CANDIDATURE
            // =========================

            modelBuilder.Entity<Candidature>()
                .HasOne(c => c.Candidat)
                .WithMany()
                .HasForeignKey(c => c.IdCandidat)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Candidature>()
                .HasOne(c => c.OffreEmploi)
                .WithMany()
                .HasForeignKey(c => c.IdOffre)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Candidature>()
                .HasOne(c => c.Statut)
                .WithMany()
                .HasForeignKey(c => c.IdStatut)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // ENTRETIEN
            // =========================

            modelBuilder.Entity<Entretien>()
                .HasOne(e => e.Candidature)
                .WithMany()
                .HasForeignKey(e => e.IdCandidature)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // ANALYSE CV (AI result for one candidature)
            // =========================

            modelBuilder.Entity<AnalyseCV>()
                .HasOne(a => a.Candidature)
                .WithMany()
                .HasForeignKey(a => a.IdCandidature)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // PREDICTION IA -> TYPE PREDICTION
            // =========================

            modelBuilder.Entity<PredictionIA>()
                .HasOne(p => p.TypePrediction)
                .WithMany()
                .HasForeignKey(p => p.IdTypePrediction)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // OBJECTIF
            // =========================

            modelBuilder.Entity<Objectif>()
                .HasOne(o => o.Employe)
                .WithMany()
                .HasForeignKey(o => o.IdEmploye)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Objectif>()
                .HasOne(o => o.Statut)
                .WithMany()
                .HasForeignKey(o => o.IdStatut)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // EVALUATION
            // =========================

            modelBuilder.Entity<Evaluation>()
                .HasOne(e => e.Employe)
                .WithMany()
                .HasForeignKey(e => e.IdEmploye)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Evaluation>()
                .HasOne(e => e.Objectif)
                .WithMany()
                .HasForeignKey(e => e.IdObjectif)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // PREDICTION IA
            // =========================

            modelBuilder.Entity<PredictionIA>()
                .HasOne(p => p.Employe)
                .WithMany()
                .HasForeignKey(p => p.IdEmploye)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // JOURNAL ACTION
            // =========================

            modelBuilder.Entity<JournalAction>()
                .HasOne(j => j.Administrateur)
                .WithMany(a => a.JournauxActions)
                .HasForeignKey(j => j.IdAdministrateur)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // ADMINISTRATEUR
            // =========================

            modelBuilder.Entity<Administrateur>()
                .HasIndex(a => a.Email)
                .IsUnique();
        }
    }
}
