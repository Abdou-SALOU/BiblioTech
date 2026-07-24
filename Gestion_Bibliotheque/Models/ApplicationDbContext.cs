using Microsoft.EntityFrameworkCore;

namespace Gestion_Bibliotheque.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Auteur>            Auteurs            { get; set; }
        public DbSet<Livre>             Livres             { get; set; }
        public DbSet<Membre>            Membres            { get; set; }
        public DbSet<Emprunt>           Emprunts           { get; set; }
        public DbSet<Notation>          Notations          { get; set; }
        public DbSet<Genre>             Genres             { get; set; }
        public DbSet<CompteUtilisateur> CompteUtilisateurs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Livre>()
                .HasOne(l => l.Auteur)
                .WithMany(a => a.Livres)
                .HasForeignKey(l => l.AuteurId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Emprunt>()
                .HasOne(e => e.Membre)
                .WithMany(m => m.Emprunts)
                .HasForeignKey(e => e.MembreId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Emprunt>()
                .HasOne(e => e.Livre)
                .WithMany(l => l.Emprunts)
                .HasForeignKey(e => e.LivreId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notation>()
                .HasOne(n => n.Livre)
                .WithMany(l => l.Notations)
                .HasForeignKey(n => n.LivreId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CompteUtilisateur>()
                .HasOne(c => c.Membre)
                .WithMany()
                .HasForeignKey(c => c.MembreId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<CompteUtilisateur>()
                .HasIndex(c => c.Email)
                .IsUnique();
        }
    }
}
