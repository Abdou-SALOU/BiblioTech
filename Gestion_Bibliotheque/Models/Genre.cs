using System.ComponentModel.DataAnnotations;

namespace Gestion_Bibliotheque.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du genre est obligatoire")]
        [Display(Name = "Genre")]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [MaxLength(500)]
        public string? Description { get; set; }

        [Display(Name = "Couleur")]
        [MaxLength(7)]
        public string Couleur { get; set; } = "#6366f1";

        [Display(Name = "Icône Bootstrap")]
        [MaxLength(50)]
        public string Icone { get; set; } = "bi-bookmark";

        public List<Livre> Livres { get; set; } = new();
    }
}
