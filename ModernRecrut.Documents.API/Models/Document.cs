namespace ModernRecrut.Documents.API.Models
{
    public class Document
    {
        public string IdUtilisateur { get; set; }
        public string TypeDocument { get; set; } = string.Empty;
        public IFormFile Fichier { get; set; } = null!;


    }
}
