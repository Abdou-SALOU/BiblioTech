using System.ComponentModel.DataAnnotations;

namespace Gestion_Bibliotheque.Models
{
    public class CompteUtilisateur
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Prenom { get; set; } = "";

        [Required, MaxLength(100)]
        public string Nom { get; set; } = "";

        [Required, MaxLength(200), EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string MotDePasseHash { get; set; } = "";

        [MaxLength(20)]
        public string Role { get; set; } = "Lecteur";  // "Bibliothecaire" | "Lecteur"

        public int? MembreId { get; set; }
        public Membre? Membre { get; set; }

        public DateTime DateInscription { get; set; } = DateTime.Now;
    }
}
