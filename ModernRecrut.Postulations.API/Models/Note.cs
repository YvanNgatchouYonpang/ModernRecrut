using System.Text.Json.Serialization;

namespace ModernRecrut.Postulations.API.Models
{
    public class Note
    {
        public int ID { get; set; }

        public string NoteTexte { get; set; } = string.Empty;

        public string NomEmeteur { get; set; } = string.Empty;

        public string PostulationID { get; set; } = string.Empty;

        [JsonIgnore]
        public Postulation? Postulation { get; set; }
    }
}
