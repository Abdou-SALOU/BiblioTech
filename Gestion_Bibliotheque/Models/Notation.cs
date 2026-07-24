using System.ComponentModel.DataAnnotations;

namespace Gestion_Bibliotheque.Models
{
    public class Notation
    {
        public int Id { get; set; }

        [Required]
        public int LivreId { get; set; }
        public Livre? Livre { get; set; }

        [Required(ErrorMessage = "Veuillez donner une note")]
        [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5")]
        [Display(Name = "Note")]
        public int Note { get; set; }

        [Display(Name = "Commentaire")]
        [MaxLength(1000)]
        public string? Commentaire { get; set; }

        [Required(ErrorMessage = "Votre prénom est requis")]
        [Display(Name = "Votre prénom")]
        [MaxLength(100)]
        public string NomLecteur { get; set; } = string.Empty;

        public DateTime DateNotation { get; set; } = DateTime.Now;
    }
}
