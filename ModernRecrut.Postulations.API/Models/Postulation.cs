namespace ModernRecrut.Postulations.API.Models
{
    public class Postulation
    {
        public string ID { get; set; } = Guid.NewGuid().ToString();

        public string IdCandidat { get; set; } = string.Empty;

        public int OffreEmploiID { get; set; }

        public decimal PretentionSalariale { get; set; }

        public DateTime DateDisponibilite { get; set; }

        public Note? Note { get; set; }
    }
}
