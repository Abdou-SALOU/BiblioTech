using System.ComponentModel.DataAnnotations;

namespace Gestion_Bibliotheque.Models
{
    public class Emprunt
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le membre est obligatoire")]
        [Display(Name = "Membre")]
        public int MembreId { get; set; }

        public Membre? Membre { get; set; }

        [Required(ErrorMessage = "Le livre est obligatoire")]
        [Display(Name = "Livre")]
        public int LivreId { get; set; }

        public Livre? Livre { get; set; }

        [Required(ErrorMessage = "La date d'emprunt est obligatoire")]
        [Display(Name = "Date d'emprunt")]
        [DataType(DataType.Date)]
        public DateTime DateEmprunt { get; set; }

        [Display(Name = "Date d'échéance")]
        [DataType(DataType.Date)]
        public DateTime? DateEcheance { get; set; }

        [Display(Name = "Date de retour")]
        [DataType(DataType.Date)]
        public DateTime? DateRetour { get; set; }

        // "Approuve" | "EnAttente" | "Refuse"
        public string Statut { get; set; } = "Approuve";

        public bool EstRendu     => DateRetour.HasValue;
        public bool EstEnRetard  => Statut == "Approuve" && !EstRendu && DateEcheance.HasValue && DateTime.Today > DateEcheance.Value;
        public bool EstEnAttente => Statut == "EnAttente";
        public bool EstRefuse    => Statut == "Refuse";

        public int JoursRetard
        {
            get
            {
                if (Statut != "Approuve" || !DateEcheance.HasValue) return 0;
                var reference = DateRetour.HasValue ? DateRetour.Value.Date : DateTime.Today;
                var jours = (int)(reference - DateEcheance.Value.Date).TotalDays;
                return jours > 0 ? jours : 0;
            }
        }
    }
}
