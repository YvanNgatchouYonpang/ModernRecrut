using System.ComponentModel.DataAnnotations;

namespace ModernRecrut.MVC.Models
{
    public class Document
    {
        public Guid Id { get; set; }

        public string IdUtilisateur { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Chemin { get; set; } = string.Empty;

        public ApplicationUser? Utilisateur { get; set; }
    }
}
