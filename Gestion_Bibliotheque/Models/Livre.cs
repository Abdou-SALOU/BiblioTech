using System.ComponentModel.DataAnnotations;

namespace Gestion_Bibliotheque.Models
{
    public class Livre
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire")]
        [MaxLength(255, ErrorMessage = "Le titre ne peut pas dépasser 255 caractères")]
        [Display(Name = "Titre")]
        public string Titre { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'ISBN est obligatoire")]
        [MaxLength(20, ErrorMessage = "L'ISBN ne peut pas dépasser 20 caractères")]
        [RegularExpression(@"^(?:\d{9}[\dXx]|\d{13}|[\d-]{10,17})$", ErrorMessage = "Format ISBN invalide (ex: 978-2-07-036822-8 ou 9782070368228)")]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; } = string.Empty;

        [Range(1800, 2100, ErrorMessage = "L'année doit être entre 1800 et 2100")]
        [Display(Name = "Année de publication")]
        public int AnneePublication { get; set; }

        [Required(ErrorMessage = "L'auteur est obligatoire")]
        [Display(Name = "Auteur")]
        public int AuteurId { get; set; }

        [Display(Name = "Description")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        public Auteur? Auteur { get; set; }

        public List<Emprunt>  Emprunts  { get; set; } = new();
        public List<Notation> Notations { get; set; } = new();
        public List<Genre>    Genres    { get; set; } = new();

        public double? NoteMoyenne => Notations.Any() ? Notations.Average(n => n.Note) : null;
        public int     NbNotations => Notations.Count;

        public bool EstDisponible => !Emprunts.Any(e => e.Statut == "Approuve" && e.DateRetour == null);

        public Emprunt? EmpruntActif => Emprunts.FirstOrDefault(e => e.Statut == "Approuve" && e.DateRetour == null);
    }
}
