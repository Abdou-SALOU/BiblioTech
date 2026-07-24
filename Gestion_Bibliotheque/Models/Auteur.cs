using System.ComponentModel.DataAnnotations;

namespace Gestion_Bibliotheque.Models
{
    public class Auteur
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [MaxLength(100, ErrorMessage = "Le prénom ne peut pas dépasser 100 caractères")]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "La nationalité est obligatoire")]
        [MaxLength(100, ErrorMessage = "La nationalité ne peut pas dépasser 100 caractères")]
        [Display(Name = "Nationalité")]
        public string Nationalite { get; set; } = string.Empty;

        public List<Livre> Livres { get; set; } = new();
    }
}
