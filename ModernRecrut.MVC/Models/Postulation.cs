namespace ModernRecrut.MVC.Models
{
    public class Postulation
    {
        public string Id { get; set; } = string.Empty;

        public string IdCandidat { get; set; } = string.Empty;

        public int OffreDEmploiID { get; set; }

        public decimal PretentionSalariale { get; set; }

        public DateTime DateDisponibilite { get; set; }
    }
}
